"use server";

import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";
import {
  BackendError,
  createProcesoInBackend,
  deleteProcesoInBackend,
  enviarProcesosInBackend,
  getProcesoInBackend,
  listProcesosInBackend,
  updateProcesoInBackend,
} from "@/lib/backend/client";
import type {
  ActualizarProcesoRequest,
  CrearProcesoRequest,
  ParteProcesoRequest,
  Proceso,
} from "@/lib/backend/types";
import { ROLE_ADMINISTRADOR_DEL_DESPACHO } from "@/lib/auth/modules";
import { getSession } from "@/lib/auth/session-claims";
import { esIdentificadorValido } from "@/lib/despachos/despacho-validation";
import {
  getProcesoValidationError,
  parseTipoPersona,
  type ParteValidable,
} from "@/lib/procesos/proceso-validation";

const PROCESOS_PATH = "/dashboard/procesos/origen";
const DEFAULT_ERROR_MESSAGE = "No se pudo completar la operación. Intenta más tarde.";
const MAX_PAGINAS_PENDIENTES = 50;

/** Resultado de una acción de procesos, que la interfaz muestra como notificación. */
export type ProcesoActionState = {
  ok: boolean;
  message: string | null;
};

/** Resultado de consultar el detalle de un proceso. */
export type ProcesoDetalleResult =
  | { ok: true; proceso: Proceso }
  | { ok: false; message: string };

/** Resultado de consultar todos los procesos pendientes de una medida. */
export type ProcesosPendientesResult =
  | { ok: true; procesos: Proceso[] }
  | { ok: false; message: string };

/**
 * Registra un proceso pendiente de envío.
 * @param _estadoPrevio Estado anterior que exige `useActionState`; no se usa.
 * @param formData Datos del proceso y sus partes.
 * @returns Resultado para la interfaz.
 */
export async function crearProcesoAction(
  _estadoPrevio: ProcesoActionState,
  formData: FormData,
): Promise<ProcesoActionState> {
  const session = await getSesionDespacho();

  const medidaId = leerTexto(formData, "medidaId");
  const despachoOrigenId = leerTexto(formData, "despachoOrigenId");
  const distribucionId = leerTexto(formData, "DistribucionId");
  if (
    !esIdentificadorValido(medidaId)
    || !esIdentificadorValido(despachoOrigenId)
    || !esIdentificadorValido(distribucionId)
  ) {
    return { ok: false, message: "La medida, el despacho o el destino no son válidos." };
  }

  const datos = leerDatosProceso(formData);
  const errorValidacion = getProcesoValidationError({ ...datos, distribucionId });
  if (errorValidacion) {
    return { ok: false, message: errorValidacion };
  }

  const solicitud: CrearProcesoRequest = {
    ...construirSolicitud(datos),
    distribucionId,
  };

  try {
    await createProcesoInBackend(session.token, medidaId, despachoOrigenId, solicitud);
  } catch (error) {
    return manejarErrorAccion(error, "No se pudo registrar el proceso.");
  }

  revalidatePath(PROCESOS_PATH);
  return { ok: true, message: "El proceso se registró correctamente." };
}

/**
 * Actualiza un proceso pendiente de envío.
 * @param _estadoPrevio Estado anterior que exige `useActionState`; no se usa.
 * @param formData Identificador y datos del proceso.
 * @returns Resultado para la interfaz.
 */
export async function actualizarProcesoAction(
  _estadoPrevio: ProcesoActionState,
  formData: FormData,
): Promise<ProcesoActionState> {
  const session = await getSesionDespacho();
  const id = leerTexto(formData, "id");
  if (!esIdentificadorValido(id)) {
    return { ok: false, message: "El proceso solicitado no es válido." };
  }

  const datos = leerDatosProceso(formData);
  const errorValidacion = getProcesoValidationError(datos);
  if (errorValidacion) {
    return { ok: false, message: errorValidacion };
  }

  const solicitud: ActualizarProcesoRequest = construirSolicitud(datos);

  try {
    await updateProcesoInBackend(session.token, id, solicitud);
  } catch (error) {
    return manejarErrorAccion(error, "No se pudo actualizar el proceso.");
  }

  revalidatePath(PROCESOS_PATH);
  return { ok: true, message: "El proceso se actualizó correctamente." };
}

/**
 * Elimina lógicamente un proceso pendiente.
 * @param id Identificador del proceso.
 * @returns Resultado para la interfaz.
 */
export async function eliminarProcesoAction(id: string): Promise<ProcesoActionState> {
  const session = await getSesionDespacho();
  if (!esIdentificadorValido(id)) {
    return { ok: false, message: "El proceso solicitado no es válido." };
  }

  try {
    await deleteProcesoInBackend(session.token, id);
  } catch (error) {
    return manejarErrorAccion(error, "No se pudo eliminar el proceso.");
  }

  revalidatePath(PROCESOS_PATH);
  return { ok: true, message: "El proceso se eliminó correctamente." };
}

/**
 * Envía los procesos seleccionados al despacho destino.
 * @param _estadoPrevio Estado anterior que exige `useActionState`; no se usa.
 * @param formData Medida, despacho origen, distribución, procesos y nota.
 * @returns Resultado para la interfaz.
 */
export async function enviarProcesosAction(
  _estadoPrevio: ProcesoActionState,
  formData: FormData,
): Promise<ProcesoActionState> {
  const session = await getSesionDespacho();

  const medidaId = leerTexto(formData, "medidaId");
  const despachoOrigenId = leerTexto(formData, "despachoOrigenId");
  const distribucionId = leerTexto(formData, "DistribucionId");
  if (
    !esIdentificadorValido(medidaId)
    || !esIdentificadorValido(despachoOrigenId)
    || !esIdentificadorValido(distribucionId)
  ) {
    return { ok: false, message: "La medida, el despacho o el destino no son válidos." };
  }

  const procesoIds = formData
    .getAll("ProcesoIds")
    .filter((valor): valor is string => typeof valor === "string" && valor !== "");

  if (procesoIds.length === 0) {
    return { ok: false, message: "Seleccione al menos un proceso para enviar." };
  }
  if (procesoIds.some((id) => !esIdentificadorValido(id))) {
    return { ok: false, message: "Uno de los procesos seleccionados no es válido." };
  }

  const nota = leerTexto(formData, "Nota") || null;
  if (nota && nota.length > 500) {
    return { ok: false, message: "La nota de envío no puede superar los 500 caracteres." };
  }

  try {
    const resultado = await enviarProcesosInBackend(session.token, medidaId, despachoOrigenId, {
      distribucionId,
      procesoIds,
      nota,
    });
    revalidatePath(PROCESOS_PATH);
    return {
      ok: true,
      message: `Se enviaron ${resultado.enviados} proceso(s) a ${resultado.destinatarioNombre}.`,
    };
  } catch (error) {
    return manejarErrorAccion(
      error,
      "No se pudieron enviar los procesos. Los procesos continúan pendientes.",
    );
  }
}

/**
 * Consulta el detalle de un proceso.
 * @param id Identificador del proceso.
 * @returns El detalle o un mensaje de error.
 */
export async function obtenerProcesoAction(id: string): Promise<ProcesoDetalleResult> {
  const session = await getSesionDespacho();
  if (!esIdentificadorValido(id)) {
    return { ok: false, message: "El proceso solicitado no es válido." };
  }

  try {
    return { ok: true, proceso: await getProcesoInBackend(session.token, id) };
  } catch (error) {
    if (error instanceof BackendError && error.status === 401) {
      redirect("/login");
    }
    console.error("Error al consultar el proceso:", error);
    return {
      ok: false,
      message: error instanceof BackendError ? error.message : DEFAULT_ERROR_MESSAGE,
    };
  }
}

/**
 * Obtiene todos los procesos pendientes de una medida, recorriendo sus páginas.
 * @param medidaId Identificador de la medida.
 * @param despachoOrigenId Identificador del despacho origen.
 * @returns Los procesos pendientes o un mensaje de error.
 */
export async function obtenerProcesosPendientesAction(
  medidaId: string,
  despachoOrigenId: string,
): Promise<ProcesosPendientesResult> {
  const session = await getSesionDespacho();
  if (!esIdentificadorValido(medidaId) || !esIdentificadorValido(despachoOrigenId)) {
    return { ok: false, message: "La medida o el despacho no son válidos." };
  }

  try {
    const primeraPagina = await listProcesosInBackend(session.token, medidaId, despachoOrigenId, {
      pagina: 1,
      tamano: 100,
      busqueda: "",
    });
    const procesos = [...primeraPagina.items];
    const totalPaginas = Math.min(primeraPagina.totalPaginas, MAX_PAGINAS_PENDIENTES);

    for (let pagina = 2; pagina <= totalPaginas; pagina++) {
      const siguiente = await listProcesosInBackend(session.token, medidaId, despachoOrigenId, {
        pagina,
        tamano: 100,
        busqueda: "",
      });
      procesos.push(...siguiente.items);
    }

    return {
      ok: true,
      procesos: procesos.filter((proceso) => proceso.estadoEnvio === "Pendiente"),
    };
  } catch (error) {
    if (error instanceof BackendError && error.status === 401) {
      redirect("/login");
    }
    console.error("Error al consultar los procesos pendientes:", error);
    return {
      ok: false,
      message: error instanceof BackendError ? error.message : DEFAULT_ERROR_MESSAGE,
    };
  }
}

// Exige sesión y rol de Administrador del Despacho.
async function getSesionDespacho() {
  const session = await getSession();
  if (!session) {
    redirect("/login");
  }
  if (!session.roles.includes(ROLE_ADMINISTRADOR_DEL_DESPACHO)) {
    redirect("/dashboard");
  }
  return session;
}

// Lee y normaliza los datos del proceso desde el formulario.
function leerDatosProceso(formData: FormData) {
  return {
    codigo: leerTexto(formData, "Codigo"),
    estadoProceso: leerTexto(formData, "EstadoProceso"),
    fechaUltimaActuacion: leerTexto(formData, "FechaUltimaActuacion"),
    linkProceso: leerTexto(formData, "LinkProceso") || null,
    observaciones: leerTexto(formData, "Observaciones") || null,
    demandantes: leerPartes(formData, "Demandantes"),
    demandados: leerPartes(formData, "Demandados"),
  };
}

type ParteForm = {
  tipoPersona: string;
  primerNombre: string;
  segundoNombre: string;
  primerApellido: string;
  segundoApellido: string;
  razonSocial: string;
  correoElectronico: string;
};

const PARTE_VACIA: ParteForm = {
  tipoPersona: "",
  primerNombre: "",
  segundoNombre: "",
  primerApellido: "",
  segundoApellido: "",
  razonSocial: "",
  correoElectronico: "",
};

// Nombres de los campos del formulario y su propiedad en la parte.
const CAMPOS_PARTE: Record<string, keyof ParteForm> = {
  TipoPersona: "tipoPersona",
  PrimerNombre: "primerNombre",
  SegundoNombre: "segundoNombre",
  PrimerApellido: "primerApellido",
  SegundoApellido: "segundoApellido",
  RazonSocial: "razonSocial",
  CorreoElectronico: "correoElectronico",
};

// Lee las partes de un rol desde campos "Demandantes[0].TipoPersona", etc.
function leerPartes(formData: FormData, prefijo: "Demandantes" | "Demandados"): ParteValidable[] {
  const filas = new Map<number, ParteForm>();
  const patron = new RegExp(`^${prefijo}\\[(\\d+)\\]\\.(\\w+)$`);

  for (const [nombre, valor] of formData.entries()) {
    const coincidencia = patron.exec(nombre);
    if (!coincidencia || typeof valor !== "string") {
      continue;
    }

    const indice = Number.parseInt(coincidencia[1], 10);
    const campo = CAMPOS_PARTE[coincidencia[2]];
    if (!campo) {
      continue;
    }

    const fila = filas.get(indice) ?? { ...PARTE_VACIA };
    fila[campo] = valor;
    filas.set(indice, fila);
  }

  return [...filas.entries()]
    .sort(([a], [b]) => a - b)
    .map(([, fila]) => fila);
}

// Convierte los datos validados al cuerpo JSON que espera el backend.
function construirSolicitud(datos: ReturnType<typeof leerDatosProceso>) {
  return {
    codigo: datos.codigo,
    estadoProceso: datos.estadoProceso,
    fechaUltimaActuacion: datos.fechaUltimaActuacion,
    linkProceso: datos.linkProceso,
    observaciones: datos.observaciones,
    demandantes: datos.demandantes.map(construirParte),
    demandados: datos.demandados.map(construirParte),
  };
}

// Convierte una parte validada al contrato del backend.
function construirParte(parte: ParteValidable): ParteProcesoRequest {
  const tipoPersona = parseTipoPersona(parte.tipoPersona);
  if (!tipoPersona) {
    throw new Error("El tipo de persona no es válido.");
  }

  if (tipoPersona === "Natural") {
    return {
      tipoPersona,
      primerNombre: parte.primerNombre?.trim() || null,
      segundoNombre: parte.segundoNombre?.trim() || null,
      primerApellido: parte.primerApellido?.trim() || null,
      segundoApellido: parte.segundoApellido?.trim() || null,
      razonSocial: null,
      correoElectronico: parte.correoElectronico?.trim() ?? "",
    };
  }

  return {
    tipoPersona,
    primerNombre: null,
    segundoNombre: null,
    primerApellido: null,
    segundoApellido: null,
    razonSocial: parte.razonSocial?.trim() || null,
    correoElectronico: parte.correoElectronico?.trim() ?? "",
  };
}

function leerTexto(formData: FormData, nombre: string): string {
  const valor = formData.get(nombre);
  return typeof valor === "string" ? valor.trim() : "";
}

// Convierte un fallo del backend en un resultado para la interfaz.
function manejarErrorAccion(error: unknown, fallback: string): ProcesoActionState {
  if (error instanceof BackendError) {
    if (error.status === 401) {
      redirect("/login");
    }
    return { ok: false, message: error.message };
  }

  console.error("Error en una acción de procesos:", error);
  return { ok: false, message: fallback };
}
