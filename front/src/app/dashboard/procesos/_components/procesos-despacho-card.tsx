import type { ReactNode } from "react";
import { Building2, Mail, MapPin, Scale } from "lucide-react";
import type { DespachoProceso } from "@/lib/backend/types";
import { TipoDespachoBadge } from "./procesos-badges";

type ProcesosDespachoCardProps = {
  despachos: DespachoProceso[];
  seleccionado?: DespachoProceso;
  consejoSeccionalNombre?: string;
};

/** Información del despacho origen del usuario. */
export function ProcesosDespachoCard({
  despachos,
  seleccionado,
  consejoSeccionalNombre,
}: ProcesosDespachoCardProps) {
  const visibles = seleccionado ? [seleccionado] : despachos;

  if (visibles.length === 0) {
    return (
      <p className="rounded-2xl border border-dashed border-corporativo-azul/20 bg-white/70 p-4 text-center text-sm text-slate-600">
        Su usuario no tiene un despacho origen asignado en ninguna medida.
      </p>
    );
  }

  return (
    <div className={visibles.length > 1 ? "grid gap-3 lg:grid-cols-2" : ""}>
      {visibles.map((despacho) => (
        <article
          key={despacho.id}
          className="rounded-2xl border border-corporativo-azul/10 bg-white p-4 shadow-sm"
        >
          <div className="flex flex-wrap items-start justify-between gap-3">
            <div className="flex min-w-0 items-center gap-3">
              <span className="flex h-11 w-11 shrink-0 items-center justify-center rounded-xl bg-corporativo-azul/10 text-corporativo-azul">
                <Building2 className="h-5 w-5" />
              </span>
              <div className="min-w-0">
                <h2 className="truncate text-base font-semibold text-slate-800">{despacho.nombre}</h2>
                <p className="text-sm text-slate-500">
                  Código{" "}
                  <span className="font-mono font-semibold text-corporativo-azul">
                    {despacho.codigo}
                  </span>
                </p>
              </div>
            </div>
            <div className="flex flex-wrap items-center gap-2">
              <TipoDespachoBadge esDescongestion={despacho.esDescongestion} />
              <span className="rounded-full bg-slate-100 px-2.5 py-0.5 text-xs font-medium text-slate-600">
                {despacho.estado}
              </span>
            </div>
          </div>

          <dl className="mt-4 grid gap-3 text-sm sm:grid-cols-2">
            <Dato
              icono={<Scale className="h-4 w-4" />}
              etiqueta="Jurisdicción"
              valor={despacho.jurisdiccionNombre}
            />
            <Dato
              icono={<Building2 className="h-4 w-4" />}
              etiqueta="Especialidad"
              valor={despacho.especialidadNombre ?? "Sin especialidad"}
            />
            <Dato
              icono={<MapPin className="h-4 w-4" />}
              etiqueta="Ubicación"
              valor={[despacho.municipioNombre, despacho.distritoNombre, despacho.circuitoNombre]
                .filter(Boolean)
                .join(" · ")}
            />
            <Dato
              icono={<Mail className="h-4 w-4" />}
              etiqueta="Consejo Seccional"
              valor={consejoSeccionalNombre ?? "No disponible"}
            />
          </dl>

          {(despacho.direccion || despacho.correo) && (
            <p className="mt-3 border-t border-slate-100 pt-3 text-xs text-slate-500">
              {despacho.direccion && <span>{despacho.direccion}</span>}
              {despacho.direccion && despacho.correo && <span aria-hidden="true"> · </span>}
              {despacho.correo && <span>{despacho.correo}</span>}
            </p>
          )}
        </article>
      ))}
    </div>
  );
}

function Dato({
  icono,
  etiqueta,
  valor,
}: {
  icono: ReactNode;
  etiqueta: string;
  valor: string;
}) {
  return (
    <div className="flex items-start gap-2">
      <span className="mt-0.5 text-corporativo-azul/70">{icono}</span>
      <div className="min-w-0">
        <dt className="text-[11px] font-medium tracking-wide text-slate-500 uppercase">{etiqueta}</dt>
        <dd className="break-words text-sm text-slate-800">{valor || "—"}</dd>
      </div>
    </div>
  );
}
