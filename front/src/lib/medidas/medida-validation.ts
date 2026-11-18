/** Extensiones permitidas para los archivos de una medida: PDF, Word y Excel. */
export const EXTENSIONES_ARCHIVO_MEDIDA = [".pdf", ".doc", ".docx", ".xls", ".xlsx"];

/** Tamaño máximo por archivo: 15 MB. Debe coincidir con el límite del backend. */
export const TAMANO_MAXIMO_ARCHIVO_BYTES = 15 * 1024 * 1024;

/** Archivo mínimo que necesita la validación: nombre y tamaño. */
type ArchivoValidable = { name: string; size: number };

/**
 * Valida la extensión y el tamaño de un archivo de la medida.
 * @param archivo Archivo seleccionado.
 * @returns Mensaje de error en español, o null si el archivo es válido.
 */
export function getArchivoValidationError(archivo: ArchivoValidable): string | null {
  const extension = archivo.name.slice(archivo.name.lastIndexOf(".")).toLowerCase();
  if (!EXTENSIONES_ARCHIVO_MEDIDA.includes(extension)) {
    return "El archivo debe ser PDF, Word o Excel.";
  }
  if (archivo.size === 0) {
    return "El archivo está vacío.";
  }
  if (archivo.size > TAMANO_MAXIMO_ARCHIVO_BYTES) {
    return "El archivo no puede superar los 15 MB.";
  }
  return null;
}

/**
 * Valida que la fecha fin sea posterior a la fecha de inicio.
 * Las fechas llegan en formato ISO (AAAA-MM-DD), por lo que se comparan como texto.
 * Si alguna falta, no se valida aquí: el campo obligatorio ya lo indica.
 * @param fechaInicio Fecha de inicio de la vigencia.
 * @param fechaFin Fecha de fin de la vigencia.
 * @returns Mensaje de error en español, o null si las fechas son válidas.
 */
export function getFechasValidationError(fechaInicio: string, fechaFin: string): string | null {
  if (!fechaInicio || !fechaFin) {
    return null;
  }
  if (fechaFin <= fechaInicio) {
    return "La fecha de fin debe ser posterior a la fecha de inicio.";
  }
  return null;
}

/**
 * Valida que el despacho origen y el destino de una distribución sean distintos.
 * @param despachoOrigenId Despacho que envía los procesos.
 * @param despachoDestinoId Despacho que recibe los procesos.
 * @returns Mensaje de error en español, o null si la distribución es válida.
 */
export function getDistribucionValidationError(
  despachoOrigenId: string,
  despachoDestinoId: string,
): string | null {
  if (despachoOrigenId && despachoOrigenId === despachoDestinoId) {
    return "El despacho origen y el destino deben ser diferentes.";
  }
  return null;
}

/**
 * Obtiene los despachos únicos (origen o destino) que aparecen en las distribuciones, sin vacíos.
 * @param distribuciones Filas de distribución con sus despachos.
 * @returns Identificadores de despacho sin repetir.
 */
export function obtenerDespachosDistribucion(
  distribuciones: { despachoOrigenId: string; despachoDestinoId: string }[],
): string[] {
  const despachos = distribuciones.flatMap((fila) => [fila.despachoOrigenId, fila.despachoDestinoId]);
  return [...new Set(despachos.filter((id) => id !== ""))];
}

/**
 * Valida la asignación de administradores: cada despacho de la distribución debe tener un administrador
 * y un mismo usuario no puede administrar dos despachos distintos de la medida.
 * Las filas se generan desde la distribución, por lo que no pueden existir despachos ajenos.
 * @param despachosDistribucion Despachos únicos que aparecen como origen o destino.
 * @param usuariosPorDespacho Usuario elegido para cada despacho (clave: id de despacho).
 * @returns Mensaje de error en español, o null si la asignación es válida.
 */
export function getAdministradoresValidationError(
  despachosDistribucion: string[],
  usuariosPorDespacho: Record<string, string>,
): string | null {
  const usuarios = despachosDistribucion.map((despachoId) => usuariosPorDespacho[despachoId] ?? "");

  if (usuarios.some((usuarioId) => usuarioId === "")) {
    return "Cada despacho de la distribución debe tener un administrador.";
  }
  if (new Set(usuarios).size !== usuarios.length) {
    return "Un mismo administrador no puede asignarse a dos despachos de la medida.";
  }
  return null;
}
