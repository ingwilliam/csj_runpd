import { esIdentificadorValido } from "@/lib/despachos/despacho-validation";

/** Cantidad de procesos que se muestran por página. */
export const TAMANO_PAGINA_PROCESOS = 20;

/** Ruta de la pantalla de procesos del despacho origen. */
export const PROCESOS_ORIGEN_PATH = "/dashboard/procesos/origen";

const MAX_BUSQUEDA = 100;
const MAX_PAGINA = 1_000_000;

type SearchParams = Record<string, string | string[] | undefined>;

/** Filtros normalizados de la pantalla de procesos de origen. */
export type FiltrosProcesos = {
  medidaId: string;
  despachoOrigenId: string;
  pagina: number;
  busqueda: string;
};

/** Toma el primer valor cuando un parámetro de URL se repite. */
function getPrimerValor(valor: string | string[] | undefined): string | undefined {
  return Array.isArray(valor) ? valor[0] : valor;
}

/**
 * Normaliza los parámetros de URL de la pantalla de procesos.
 * @param params Parámetros recibidos por la página.
 * @returns Medida y despacho válidos, página y búsqueda.
 */
export function parseFiltrosProcesos(params: SearchParams): FiltrosProcesos {
  const medida = getPrimerValor(params.medida) ?? "";
  const despacho = getPrimerValor(params.despacho) ?? "";
  const seleccionValida = esIdentificadorValido(medida) && esIdentificadorValido(despacho);
  const pagina = Number.parseInt(getPrimerValor(params.pagina) ?? "", 10);
  const busqueda = getPrimerValor(params.busqueda)?.trim() ?? "";

  return {
    medidaId: seleccionValida ? medida : "",
    despachoOrigenId: seleccionValida ? despacho : "",
    pagina: Number.isFinite(pagina) && pagina >= 1 ? Math.min(pagina, MAX_PAGINA) : 1,
    busqueda: busqueda.slice(0, MAX_BUSQUEDA),
  };
}

/**
 * Construye la URL de la pantalla de procesos a partir de los filtros.
 * @param filtros Selección, página y búsqueda que deben conservarse.
 * @returns Ruta interna con los parámetros necesarios.
 */
export function buildProcesosHref(filtros: FiltrosProcesos): string {
  const params = new URLSearchParams();

  if (filtros.medidaId && filtros.despachoOrigenId) {
    params.set("medida", filtros.medidaId);
    params.set("despacho", filtros.despachoOrigenId);
  }

  if (filtros.pagina > 1) {
    params.set("pagina", String(filtros.pagina));
  }

  const busqueda = filtros.busqueda.trim();
  if (busqueda) {
    params.set("busqueda", busqueda);
  }

  const query = params.toString();
  return query ? `${PROCESOS_ORIGEN_PATH}?${query}` : PROCESOS_ORIGEN_PATH;
}

/** Clave estable para el selector de medida y despacho. */
export function getSeleccionKey(medidaId: string, despachoOrigenId: string): string {
  return `${medidaId}|${despachoOrigenId}`;
}
