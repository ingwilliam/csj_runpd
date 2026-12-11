"use server";

import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";
import {
  changeMedidaActivoInBackend,
  notificarMedidaInBackend,
  BackendError,
  createMedidaInBackend,
  getMedidaInBackend,
  solicitarAdministradorDespachoInBackend,
  updateMedidaInBackend,
} from "@/lib/backend/client";
import type {
  MedidaDetalle,
  NuevoAdministradorSolicitud,
  SolicitudAdministradorRequest,
  TipoSolicitudAdministrador,
} from "@/lib/backend/types";
import { ROLE_ADMINISTRADOR_DEL_CONSEJO_SECCIONAL } from "@/lib/auth/modules";
import { getSession } from "@/lib/auth/session-claims";
import { esIdentificadorValido } from "@/lib/despachos/despacho-validation";
import {
  getArchivoValidationError,
  getDistribucionValidationError,
  getFechasValidationError,
  getSolicitudAdministradorValidationError,
} from "@/lib/medidas/medida-validation";

const MEDIDAS_PATH = "/dashboard/medidas";
const DEFAULT_ERROR_MESSAGE = "No se pudo registrar la medida. Intenta más tarde.";

/** Resultado de registrar una medida, que la interfaz muestra como notificación. */
export type MedidaActionState = {
  ok: boolean;
  message: string | null;
};

/**
 * Registra una medida con los datos, archivos y distribuciones del formulario.
 * Solo el Administrador del Consejo Seccional puede registrarla; el backend asigna el consejo.
 * @param _estadoPrevio Estado anterior que exige `useActionState`; no se usa.
 * @param formData Campos y archivos enviados por el formulario.
 * @returns Resultado para la interfaz.
 */
export async function crearMedidaAction(
  _estadoPrevio: MedidaActionState,
  formData: FormData,
): Promise<MedidaActionState> {
  const session = await getSession();
  if (!session) {
    redirect("/login");
  }
  if (!session.roles.includes(ROLE_ADMINISTRADOR_DEL_CONSEJO_SECCIONAL)) {
    redirect("/dashboard");
  }

  // Paso 1: validar los datos con las mismas reglas del formulario, por si se envían sin la interfaz.
  const errorValidacion = getMedidaValidationError(formData, true);
  if (errorValidacion) {
    return { ok: false, message: errorValidacion };
  }

  // Paso 2: quitar los campos vacíos del formulario antes de enviarlos.
  const formulario = construirFormularioMedida(formData);

  // Paso 3: registrar la medida en el backend.
  try {
    await createMedidaInBackend(session.token, formulario);
  } catch (error) {
    return manejarErrorAccion(error);
  }

  revalidatePath(MEDIDAS_PATH);
  return { ok: true, message: "La medida se registró correctamente." };
}

// Revisa fechas, origen y destino de cada distribución, y los archivos. Devuelve el primer error o null.
// Al editar, el archivo del acuerdo es opcional: si no llega, se conserva el actual.
function getMedidaValidationError(formData: FormData, acuerdoObligatorio: boolean): string | null {
  const fechaError = getFechasValidationError(
    String(formData.get("FechaInicio") ?? ""),
    String(formData.get("FechaFin") ?? ""),
  );
  if (fechaError) {
    return fechaError;
  }

  const acuerdo = formData.get("AcuerdoArchivo");
  if (!(acuerdo instanceof File) || acuerdo.size === 0) {
    if (acuerdoObligatorio) {
      return "El archivo del acuerdo es obligatorio.";
    }
  } else {
    const acuerdoError = getArchivoValidationError(acuerdo);
    if (acuerdoError) {
      return acuerdoError;
    }
  }

  const resolucion = formData.get("ResolucionArchivo");
  if (resolucion instanceof File && resolucion.size > 0) {
    const resolucionError = getArchivoValidationError(resolucion);
    if (resolucionError) {
      return resolucionError;
    }
  }

  const distribucionError = getDistribucionesValidationError(formData);
  if (distribucionError) {
    return distribucionError;
  }

  return null;
}

// Compara el origen y el destino de cada fila "Distribuciones[i]" del formulario.
function getDistribucionesValidationError(formData: FormData): string | null {
  const origenes = new Map<string, string>();
  const destinos = new Map<string, string>();

  for (const [nombre, valor] of formData.entries()) {
    const coincidencia = /^Distribuciones\[(\d+)\]\.(DespachoOrigenId|DespachoDestinoId)$/.exec(nombre);
    if (!coincidencia || typeof valor !== "string") {
      continue;
    }

    const [, indice, campo] = coincidencia;
    if (campo === "DespachoOrigenId") {
      origenes.set(indice, valor);
    } else {
      destinos.set(indice, valor);
    }
  }

  for (const [indice, origen] of origenes) {
    const error = getDistribucionValidationError(origen, destinos.get(indice) ?? "");
    if (error) {
      return error;
    }
  }
  return null;
}

// Copia solo los campos con valor. Un input de archivo vacío llega como archivo de tamaño cero y se descarta,
// para que el backend trate los archivos opcionales como ausentes y no como inválidos.
function construirFormularioMedida(formData: FormData): FormData {
  const formulario = new FormData();

  for (const [nombre, valor] of formData.entries()) {
    if (typeof valor === "string") {
      const texto = valor.trim();
      if (texto !== "") {
        formulario.append(nombre, texto);
      }
      continue;
    }

    if (valor.size > 0) {
      formulario.append(nombre, valor);
    }
  }

  return formulario;
}

// Convierte un fallo del backend en un resultado para la interfaz.
function manejarErrorAccion(error: unknown): MedidaActionState {
  if (error instanceof BackendError) {
    if (error.status === 401) {
      redirect("/login");
    }
    return { ok: false, message: error.message };
  }

  console.error("Error al registrar la medida:", error);
  return { ok: false, message: DEFAULT_ERROR_MESSAGE };
}

/** Resultado de consultar el detalle de una medida. */
export type MedidaDetalleActionResult =
  | { ok: true; medida: MedidaDetalle }
  | { ok: false; message: string };

/**
 * Actualiza una medida con los datos, los archivos opcionales y las distribuciones del formulario.
 * @param _estadoPrevio Estado anterior que exige `useActionState`; no se usa.
 * @param formData Identificador y datos completos de la medida.
 * @returns Resultado para la interfaz.
 */
export async function actualizarMedidaAction(
  _estadoPrevio: MedidaActionState,
  formData: FormData,
): Promise<MedidaActionState> {
  const session = await getSesionConsejo();
  const id = String(formData.get("id") ?? "");
  if (!esIdentificadorValido(id)) {
    return { ok: false, message: "La medida solicitada no es válida." };
  }

  // Paso 1: validar los datos con las mismas reglas del registro, sin exigir un archivo nuevo.
  const errorValidacion = getMedidaValidationError(formData, false);
  if (errorValidacion) {
    return { ok: false, message: errorValidacion };
  }

  // Paso 2: quitar los campos vacíos y enviar la actualización con los archivos elegidos.
  const formulario = construirFormularioMedida(formData);
  try {
    await updateMedidaInBackend(session.token, id, formulario);
  } catch (error) {
    return manejarErrorAccion(error);
  }

  revalidatePath(MEDIDAS_PATH);
  return { ok: true, message: "La medida se actualizó correctamente." };
}

/**
 * Activa o inactiva una medida.
 * @param id Identificador de la medida.
 * @param activo Nuevo estado activo: `true` para activar, `false` para inactivar.
 * @returns Resultado para la interfaz.
 */
export async function cambiarActivoMedidaAction(
  id: string,
  activo: boolean,
): Promise<MedidaActionState> {
  const session = await getSesionConsejo();
  if (!esIdentificadorValido(id)) {
    return { ok: false, message: "La medida solicitada no es válida." };
  }

  try {
    await changeMedidaActivoInBackend(session.token, id, activo);
  } catch (error) {
    return manejarErrorAccion(error);
  }

  revalidatePath(MEDIDAS_PATH);
  return {
    ok: true,
    message: activo
      ? "La medida se activó correctamente."
      : "La medida se inactivó correctamente.",
  };
}

/**
 * Notifica una medida de descongestión enviando correos a cada despacho involucrado.
 * @param id Identificador de la medida.
 * @param reenvio Indica si es un reenvío de la notificación.
 * @returns Resultado para la interfaz.
 */
export async function notificarMedidaAction(
  id: string,
  reenvio: boolean,
): Promise<MedidaActionState> {
  const session = await getSesionConsejo();
  if (!esIdentificadorValido(id)) {
    return { ok: false, message: "La medida solicitada no es válida." };
  }

  try {
    await notificarMedidaInBackend(session.token, id, reenvio);
  } catch (error) {
    return manejarErrorAccion(error);
  }

  revalidatePath(MEDIDAS_PATH);
  return { ok: true, message: "La medida se notificó correctamente." };
}

/**
 * Solicita a los administradores del sistema crear o cambiar el Administrador del Despacho.
 * Solo el Administrador del Consejo Seccional puede enviar la solicitud.
 * @param _estadoPrevio Estado anterior que exige `useActionState`; no se usa.
 * @param formData Despacho, tipo y datos propuestos del nuevo administrador.
 * @returns Resultado para la interfaz.
 */
export async function solicitarAdministradorDespachoAction(
  _estadoPrevio: MedidaActionState,
  formData: FormData,
): Promise<MedidaActionState> {
  const session = await getSesionConsejo();
  const despachoId = leerTexto(formData, "despachoId");
  const tipo = leerTexto(formData, "tipo");

  if (!esIdentificadorValido(despachoId)) {
    return { ok: false, message: "El despacho seleccionado no es válido." };
  }
  if (tipo !== "Creacion" && tipo !== "Cambio") {
    return { ok: false, message: "El tipo de solicitud no es válido." };
  }

  const nuevoAdministrador: NuevoAdministradorSolicitud = {
    primerNombre: leerTexto(formData, "primerNombre"),
    segundoNombre: leerTextoOpcional(formData, "segundoNombre"),
    primerApellido: leerTexto(formData, "primerApellido"),
    segundoApellido: leerTextoOpcional(formData, "segundoApellido"),
    correoElectronico: leerTexto(formData, "correoElectronico"),
  };

  const validationError = getSolicitudAdministradorValidationError(nuevoAdministrador);
  if (validationError) {
    return { ok: false, message: validationError };
  }

  const datos: SolicitudAdministradorRequest = {
    despachoId,
    tipo: tipo as TipoSolicitudAdministrador,
    nuevoAdministrador,
  };

  try {
    await solicitarAdministradorDespachoInBackend(session.token, datos);
  } catch (error) {
    return manejarErrorAccion(error);
  }

  return {
    ok: true,
    message: "La solicitud se envió a los administradores del sistema.",
  };
}

/**
 * Consulta el detalle de una medida para mostrarlo en el diálogo.
 * @param id Identificador de la medida.
 * @returns El detalle o un mensaje de error.
 */
export async function obtenerMedidaAction(id: string): Promise<MedidaDetalleActionResult> {
  const session = await getSesionConsulta();
  if (!esIdentificadorValido(id)) {
    return { ok: false, message: "La medida solicitada no es válida." };
  }

  try {
    return { ok: true, medida: await getMedidaInBackend(session.token, id) };
  } catch (error) {
    if (error instanceof BackendError && error.status === 401) {
      redirect("/login");
    }
    console.error("Error al consultar la medida:", error);
    return {
      ok: false,
      message: error instanceof BackendError ? error.message : DEFAULT_ERROR_MESSAGE,
    };
  }
}

// Exige sesión y rol de consejo; sin ellos redirige como el resto de acciones de medidas.
async function getSesionConsejo() {
  const session = await getSession();
  if (!session) {
    redirect("/login");
  }
  if (!session.roles.includes(ROLE_ADMINISTRADOR_DEL_CONSEJO_SECCIONAL)) {
    redirect("/dashboard");
  }
  return session;
}

// Exige sesión; cualquier rol de medidas puede consultar.
async function getSesionConsulta() {
  const session = await getSession();
  if (!session) {
    redirect("/login");
  }
  return session;
}

/** Lee un campo de texto del formulario y lo recorta. */
function leerTexto(formData: FormData, nombre: string): string {
  return String(formData.get(nombre) ?? "").trim();
}

/** Lee un campo opcional: devuelve null si está vacío. */
function leerTextoOpcional(formData: FormData, nombre: string): string | null {
  return leerTexto(formData, nombre) || null;
}


