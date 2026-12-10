/** Información de vigencia de una medida para mostrarla en la interfaz. */
export type VigenciaInfo = {
  estado: "futura" | "vigente" | "por_vencer" | "vencida";
  etiqueta: string;
};

const DATE_TIME_FORMATTER = new Intl.DateTimeFormat("es-CO", {
  dateStyle: "medium",
  timeStyle: "short",
  timeZone: "America/Bogota",
});

const COLOMBIA_DATE_PARTS = new Intl.DateTimeFormat("en-CA", {
  year: "numeric",
  month: "2-digit",
  day: "2-digit",
  timeZone: "America/Bogota",
});

/** Obtiene la fecha actual en Colombia en formato AAAA-MM-DD. */
export function getHoyColombia(): string {
  const parts = COLOMBIA_DATE_PARTS.formatToParts(new Date());
  const anio = parts.find((parte) => parte.type === "year")?.value ?? "";
  const mes = parts.find((parte) => parte.type === "month")?.value ?? "";
  const dia = parts.find((parte) => parte.type === "day")?.value ?? "";
  return `${anio}-${mes}-${dia}`;
}

/** Convierte una fecha AAAA-MM-DD a DD/MM/AAAA. */
export function formatFecha(fecha: string): string {
  const [anio, mes, dia] = fecha.split("-");
  if (!anio || !mes || !dia) {
    return fecha;
  }
  return `${dia}/${mes}/${anio}`;
}

/** Convierte una fecha UTC del backend a fecha y hora legible en Colombia. */
export function formatFechaHoraUtc(fechaUtc: string): string {
  return DATE_TIME_FORMATTER.format(new Date(fechaUtc));
}

/**
 * Calcula el estado de vigencia de una medida.
 * @param fechaInicio Fecha de inicio en formato AAAA-MM-DD.
 * @param fechaFin Fecha de fin en formato AAAA-MM-DD.
 * @returns Estado y texto listo para mostrar.
 */
export function getVigenciaInfo(fechaInicio: string, fechaFin: string): VigenciaInfo {
  const hoy = getHoyColombia();

  if (hoy < fechaInicio) {
    return { estado: "futura", etiqueta: `Inicia el ${formatFecha(fechaInicio)}` };
  }

  if (hoy > fechaFin) {
    return { estado: "vencida", etiqueta: "Medida vencida" };
  }

  const diasRestantes = diferenciaEnDias(hoy, fechaFin);
  if (diasRestantes <= 60) {
    return {
      estado: "por_vencer",
      etiqueta:
        diasRestantes === 0 ? "Vence hoy" : `Vence en ${diasRestantes} día(s)`,
    };
  }

  return { estado: "vigente", etiqueta: `Vigente hasta ${formatFecha(fechaFin)}` };
}

/**
 * Calcula los días transcurridos desde una fecha AAAA-MM-DD.
 * @param fecha Fecha de referencia.
 * @returns Cantidad de días; 0 si es hoy.
 */
export function getDiasDesde(fecha: string): number {
  return diferenciaEnDias(fecha, getHoyColombia());
}

/** Texto legible de los días transcurridos desde la última actuación. */
export function getDiasDesdeTexto(fecha: string): string {
  const dias = getDiasDesde(fecha);
  if (dias === 0) {
    return "hoy";
  }
  if (dias === 1) {
    return "hace 1 día";
  }
  if (dias > 1) {
    return `hace ${dias} días`;
  }
  return "fecha futura";
}

/** Etiqueta legible del tipo de persona. */
export function getTipoPersonaLabel(tipo: string): string {
  return tipo === "Juridica" ? "Persona jurídica" : "Persona natural";
}

/** Etiqueta legible del estado de envío. */
export function getEstadoEnvioLabel(estado: string): string {
  return estado === "Enviado" ? "Enviado al despacho destino" : "Pendiente de envío";
}

// Compara dos fechas AAAA-MM-DD como días UTC completos.
function diferenciaEnDias(desde: string, hasta: string): number {
  const inicio = fechaAUtc(desde);
  const fin = fechaAUtc(hasta);
  return Math.round((fin - inicio) / 86400000);
}

function fechaAUtc(fecha: string): number {
  const [anio, mes, dia] = fecha.split("-").map(Number);
  return Date.UTC(anio, (mes || 1) - 1, dia || 1);
}
