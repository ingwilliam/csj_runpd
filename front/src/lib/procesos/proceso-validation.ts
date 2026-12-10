import type { TipoPersonaProceso } from "@/lib/backend/types";
import { getHoyColombia } from "@/lib/procesos/proceso-formato";

const CODIGO_PATTERN = /^\d{23}$/;
const FECHA_PATTERN = /^\d{4}-\d{2}-\d{2}$/;
const EMAIL_PATTERN = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
const MAX_NOMBRE_PARTE = 80;
const MAX_RAZON_SOCIAL = 200;
const MAX_CORREO = 254;
const MAX_LINK = 500;
const MAX_OBSERVACIONES = 1000;

/** Parte mínima que valida el formulario de procesos. */
export type ParteValidable = {
  tipoPersona: string;
  primerNombre?: string | null;
  segundoNombre?: string | null;
  primerApellido?: string | null;
  segundoApellido?: string | null;
  razonSocial?: string | null;
  correoElectronico?: string | null;
};

/** Datos mínimos que valida el formulario antes de enviarlos al backend. */
export type ProcesoValidable = {
  codigo: string;
  estadoProceso: string;
  fechaUltimaActuacion: string;
  linkProceso?: string | null;
  observaciones?: string | null;
  distribucionId?: string;
  demandantes: ParteValidable[];
  demandados: ParteValidable[];
};

/** Valida el código de radicación del proceso. */
export function getCodigoValidationError(codigo: string): string | null {
  if (!codigo.trim()) {
    return "El código del proceso es obligatorio.";
  }
  if (!CODIGO_PATTERN.test(codigo.trim())) {
    return "El código del proceso debe tener exactamente 23 dígitos.";
  }
  return null;
}

/** Valida la fecha de última actuación: obligatoria y no futura. */
export function getFechaActuacionValidationError(fecha: string): string | null {
  if (!fecha) {
    return "La fecha de última actuación es obligatoria.";
  }
  if (!FECHA_PATTERN.test(fecha)) {
    return "La fecha de última actuación no es válida.";
  }
  if (fecha > getHoyColombia()) {
    return "La fecha de última actuación no puede ser futura.";
  }
  return null;
}

/** Valida el enlace opcional al expediente. */
export function getLinkValidationError(link: string): string | null {
  const valor = link.trim();
  if (!valor) {
    return null;
  }
  if (valor.length > MAX_LINK) {
    return `El enlace no puede superar los ${MAX_LINK} caracteres.`;
  }

  try {
    const url = new URL(valor);
    if (url.protocol !== "http:" && url.protocol !== "https:") {
      return "El enlace debe iniciar por http:// o https://.";
    }
  } catch {
    return "El enlace no tiene un formato válido.";
  }

  return null;
}

/** Valida las observaciones opcionales. */
export function getObservacionesValidationError(observaciones: string): string | null {
  if (observaciones.trim().length > MAX_OBSERVACIONES) {
    return `Las observaciones no pueden superar los ${MAX_OBSERVACIONES} caracteres.`;
  }
  return null;
}

/** Valida que se haya seleccionado un despacho destino cuando hay varias distribuciones. */
export function getDistribucionValidationError(
  distribucionId: string,
  totalDistribuciones: number,
): string | null {
  if (totalDistribuciones > 0 && !distribucionId) {
    return "Seleccione el despacho destino.";
  }
  return null;
}

/**
 * Valida las partes del proceso.
 * @param demandantes Demandantes registrados.
 * @param demandados Demandados registrados.
 * @returns Mensaje de error en español, o null si las partes son válidas.
 */
export function getPartesValidationError(
  demandantes: ParteValidable[],
  demandados: ParteValidable[],
): string | null {
  if (demandantes.length === 0) {
    return "Debe registrar al menos un demandante.";
  }
  if (demandados.length === 0) {
    return "Debe registrar al menos un demandado.";
  }

  for (let indice = 0; indice < demandantes.length; indice++) {
    const error = getParteValidationError(demandantes[indice], "Demandante", indice + 1);
    if (error) {
      return error;
    }
  }

  for (let indice = 0; indice < demandados.length; indice++) {
    const error = getParteValidationError(demandados[indice], "Demandado", indice + 1);
    if (error) {
      return error;
    }
  }

  return null;
}

/**
 * Valida todos los datos del proceso.
 * @param datos Datos del proceso y sus partes.
 * @returns El primer error encontrado, o null si todo es válido.
 */
export function getProcesoValidationError(datos: ProcesoValidable): string | null {
  if (datos.distribucionId !== undefined && !datos.distribucionId) {
    return "Seleccione el despacho destino.";
  }
  if (!datos.estadoProceso.trim()) {
    return "El estado del proceso es obligatorio.";
  }

  return (
    getCodigoValidationError(datos.codigo)
    ?? getFechaActuacionValidationError(datos.fechaUltimaActuacion)
    ?? getLinkValidationError(datos.linkProceso ?? "")
    ?? getObservacionesValidationError(datos.observaciones ?? "")
    ?? getPartesValidationError(datos.demandantes, datos.demandados)
  );
}

function getParteValidationError(
  parte: ParteValidable,
  rol: string,
  numero: number,
): string | null {
  const prefijo = `${rol} ${numero}:`;
  if (parte.tipoPersona !== "Natural" && parte.tipoPersona !== "Juridica") {
    return `${prefijo} el tipo de persona no es válido.`;
  }

  const correo = (parte.correoElectronico ?? "").trim();
  if (!correo) {
    return `${prefijo} el correo electrónico es obligatorio.`;
  }
  if (correo.length > MAX_CORREO || !EMAIL_PATTERN.test(correo)) {
    return `${prefijo} el correo electrónico no es válido.`;
  }

  if (parte.tipoPersona === "Natural") {
    const primerNombre = (parte.primerNombre ?? "").trim();
    const primerApellido = (parte.primerApellido ?? "").trim();
    if (!primerNombre) {
      return `${prefijo} el primer nombre es obligatorio.`;
    }
    if (!primerApellido) {
      return `${prefijo} el primer apellido es obligatorio.`;
    }
    if (
      primerNombre.length > MAX_NOMBRE_PARTE
      || primerApellido.length > MAX_NOMBRE_PARTE
      || (parte.segundoNombre ?? "").trim().length > MAX_NOMBRE_PARTE
      || (parte.segundoApellido ?? "").trim().length > MAX_NOMBRE_PARTE
    ) {
      return `${prefijo} los nombres y apellidos no pueden superar los ${MAX_NOMBRE_PARTE} caracteres.`;
    }
    return null;
  }

  const razonSocial = (parte.razonSocial ?? "").trim();
  if (!razonSocial) {
    return `${prefijo} la razón social es obligatoria.`;
  }
  if (razonSocial.length > MAX_RAZON_SOCIAL) {
    return `${prefijo} la razón social no puede superar los ${MAX_RAZON_SOCIAL} caracteres.`;
  }
  return null;
}

/** Convierte un texto en un tipo de persona válido, o null si no lo es. */
export function parseTipoPersona(tipo: string): TipoPersonaProceso | null {
  return tipo === "Natural" || tipo === "Juridica" ? tipo : null;
}
