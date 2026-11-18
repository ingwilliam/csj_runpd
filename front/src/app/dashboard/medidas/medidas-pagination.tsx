import type { ReactNode } from "react";
import Link from "next/link";
import { ChevronLeft, ChevronRight } from "lucide-react";
import type { EstadoFiltroMedidas } from "@/lib/backend/types";
import { buildMedidasHref } from "./medidas-query";

type MedidasPaginationProps = {
  pagina: number;
  tamano: number;
  total: number;
  totalPaginas: number;
  busqueda: string;
  estado: EstadoFiltroMedidas;
};

/**
 * Resumen y controles de paginación del listado de medidas. Conserva la búsqueda y el estado al cambiar de página.
 */
export function MedidasPagination({
  pagina,
  tamano,
  total,
  totalPaginas,
  busqueda,
  estado,
}: MedidasPaginationProps) {
  if (total === 0) {
    return null;
  }

  const desde = (pagina - 1) * tamano + 1;
  const hasta = Math.min(pagina * tamano, total);

  return (
    <div className="flex flex-col gap-3 rounded-2xl border border-slate-200 bg-white px-4 py-3 sm:flex-row sm:items-center sm:justify-between">
      <p className="text-sm text-slate-500">
        Mostrando{" "}
        <span className="font-medium text-slate-700">
          {desde}–{hasta}
        </span>{" "}
        de <span className="font-medium text-slate-700">{total}</span>
      </p>

      {totalPaginas > 1 && (
        <nav aria-label="Paginación de medidas" className="flex items-center gap-2">
          <PageLink
            href={buildMedidasHref({ pagina: pagina - 1, busqueda, estado })}
            etiqueta="Página anterior"
            deshabilitado={pagina <= 1}
          >
            <ChevronLeft aria-hidden="true" className="h-4 w-4" />
          </PageLink>
          <span className="text-sm text-slate-600">
            Página {pagina} de {totalPaginas}
          </span>
          <PageLink
            href={buildMedidasHref({ pagina: pagina + 1, busqueda, estado })}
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

/** Enlace de paginación; se muestra como texto inactivo cuando no hay página a la que ir. */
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
  const clases = "flex h-9 w-9 items-center justify-center rounded-lg border border-slate-200 text-slate-700";

  if (deshabilitado) {
    return (
      <span aria-label={etiqueta} aria-disabled="true" className={`${clases} opacity-40`}>
        {children}
      </span>
    );
  }

  return (
    <Link href={href} aria-label={etiqueta} className={`${clases} hover:bg-corporativo-azul/5`}>
      {children}
    </Link>
  );
}
