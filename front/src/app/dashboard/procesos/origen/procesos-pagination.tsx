import type { ReactNode } from "react";
import Link from "next/link";
import { ChevronLeft, ChevronRight } from "lucide-react";
import { buildProcesosHref } from "./procesos-query";

type ProcesosPaginationProps = {
  pagina: number;
  tamano: number;
  total: number;
  totalPaginas: number;
  medidaId: string;
  despachoOrigenId: string;
  busqueda: string;
};

/** Paginación del listado de procesos, conservando la medida y la búsqueda. */
export function ProcesosPagination({
  pagina,
  tamano,
  total,
  totalPaginas,
  medidaId,
  despachoOrigenId,
  busqueda,
}: ProcesosPaginationProps) {
  if (total === 0) {
    return null;
  }

  const desde = (pagina - 1) * tamano + 1;
  const hasta = Math.min(pagina * tamano, total);

  return (
    <div className="flex flex-col gap-3 rounded-2xl border border-corporativo-azul/10 bg-white px-4 py-3 sm:flex-row sm:items-center sm:justify-between">
      <p className="text-sm text-slate-500">
        Mostrando{" "}
        <span className="font-medium text-slate-700">
          {desde}–{hasta}
        </span>{" "}
        de <span className="font-medium text-slate-700">{total}</span>
      </p>

      {totalPaginas > 1 && (
        <nav aria-label="Paginación de procesos" className="flex items-center gap-2">
          <PageLink
            href={buildProcesosHref({
              medidaId,
              despachoOrigenId,
              pagina: pagina - 1,
              busqueda,
            })}
            etiqueta="Página anterior"
            deshabilitado={pagina <= 1}
          >
            <ChevronLeft aria-hidden="true" className="h-4 w-4" />
          </PageLink>
          <span className="text-sm text-slate-600">
            Página {pagina} de {totalPaginas}
          </span>
          <PageLink
            href={buildProcesosHref({
              medidaId,
              despachoOrigenId,
              pagina: pagina + 1,
              busqueda,
            })}
            etiqueta="Página siguiente"
            deshabilitado={pagina >= totalPaginas}
          >
            <ChevronRight aria-hidden="true" className="h-4 w-4" />
          </PageLink>
        </nav>
      )}
    </div>
  );
}

function PageLink({
  href,
  etiqueta,
  deshabilitado,
  children,
}: {
  href: string;
  etiqueta: string;
  deshabilitado: boolean;
  children: ReactNode;
}) {
  const clases = "flex h-9 w-9 items-center justify-center rounded-lg border border-corporativo-azul/15 bg-white text-slate-700";

  if (deshabilitado) {
    return (
      <span aria-label={etiqueta} aria-disabled="true" className={`${clases} opacity-40`}>
        {children}
      </span>
    );
  }

  return (
    <Link href={href} aria-label={etiqueta} className={`${clases} hover:border-corporativo-azul/30 hover:bg-corporativo-azul/5`}>
      {children}
    </Link>
  );
}
