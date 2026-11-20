import type { EstadoFiltroMedidas } from "@/lib/backend/types";

/** Cantidad de medidas que se muestran por página. */
export const TAMANO_PAGINA_MEDIDAS = 20;

const MAX_BUSQUEDA = 100;
const MAX_PAGINA = 1_000_000;
const MEDIDAS_PATH = "/dashboard/medidas";

type SearchParams = Record<string, string | string[] | undefined>;

/** Filtros normalizados de la pantalla de medidas. */
export type FiltrosMedidas = {
  pagina: number;
  busqueda: string;
  estado: EstadoFiltroMedidas;
};

/** Toma el primer valor cuando un parámetro de URL se repite. */
function getPrimerValor(valor: string | string[] | undefined): string | undefined {
  return Array.isArray(valor) ? valor[0] : valor;
}

/**
 * Normaliza los parámetros de URL de la pantalla de medidas.
 * @param params Parámetros recibidos por la página.
 * @returns Página válida, búsqueda recortada y estado permitido.
 */
export function parseFiltrosMedidas(params: SearchParams): FiltrosMedidas {
  const pagina = Number.parseInt(getPrimerValor(params.pagina) ?? "", 10);
  const busqueda = getPrimerValor(params.busqueda)?.trim() ?? "";
  const estado = getPrimerValor(params.estado)?.toLowerCase();

  return {
    pagina: Number.isFinite(pagina) && pagina >= 1 ? Math.min(pagina, MAX_PAGINA) : 1,
    busqueda: busqueda.slice(0, MAX_BUSQUEDA),
    estado:
      estado === "creadas" || estado === "notificadas" || estado === "inactivas"
        ? estado
        : "todos",
  };
}

/**
 * Construye la URL de la pantalla de medidas a partir de los filtros, omitiendo los valores por defecto.
 * @param filtros Página, búsqueda y estado que deben conservarse.
 * @returns Ruta interna con los parámetros necesarios.
 */
export function buildMedidasHref(filtros: FiltrosMedidas): string {
  const params = new URLSearchParams();

  if (filtros.pagina > 1) {
    params.set("pagina", String(filtros.pagina));
  }

  const busqueda = filtros.busqueda.trim();
  if (busqueda) {
    params.set("busqueda", busqueda);
  }

  if (filtros.estado !== "todos") {
    params.set("estado", filtros.estado);
  }

  const query = params.toString();
  return query ? `${MEDIDAS_PATH}?${query}` : MEDIDAS_PATH;
}
