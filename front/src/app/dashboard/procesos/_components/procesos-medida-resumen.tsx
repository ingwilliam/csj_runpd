import { CalendarDays, FileText, Send, Users } from "lucide-react";
import type { MedidaOrigen } from "@/lib/backend/types";
import { formatFecha, getVigenciaInfo } from "@/lib/procesos/proceso-formato";
import { VigenciaBadge } from "./procesos-badges";

/** Resumen de la medida seleccionada y de sus destinos autorizados. */
export function ProcesosMedidaResumen({ medida }: { medida: MedidaOrigen }) {
  const vigencia = getVigenciaInfo(medida.fechaInicio, medida.fechaFin);
  const porcentaje =
    medida.procesosAutorizados > 0
      ? Math.min(100, Math.round((medida.procesosRegistrados / medida.procesosAutorizados) * 100))
      : 0;
  const faltan = Math.max(0, medida.procesosAutorizados - medida.procesosRegistrados);

  return (
    <div className="space-y-4 rounded-2xl border border-corporativo-azul/10 bg-[#f8fbff] p-4">
      <div className="flex flex-wrap items-start justify-between gap-3">
        <div className="space-y-1">
          <p className="font-semibold text-slate-800">
            Acuerdo {medida.acuerdoNumero} de {medida.acuerdoAnio}
          </p>
          <p className="text-sm text-slate-500">
            {medida.resolucionNumero
              ? `Resolución ${medida.resolucionNumero} de ${medida.resolucionAnio ?? ""} · `
              : ""}
            Consejo Seccional de {medida.consejoSeccionalNombre}
          </p>
          <p className="flex flex-wrap items-center gap-2 text-sm text-slate-600">
            <CalendarDays aria-hidden="true" className="h-4 w-4 text-corporativo-azul/70" />
            {formatFecha(medida.fechaInicio)} al {formatFecha(medida.fechaFin)}
            <VigenciaBadge info={vigencia} />
          </p>
        </div>
        <div className="flex flex-wrap items-center gap-2 text-sm text-slate-600">
          <span className="inline-flex items-center gap-1 rounded-full bg-slate-100 px-3 py-1">
            <FileText aria-hidden="true" className="h-4 w-4" />
            {medida.procesosAutorizados} autorizados
          </span>
          <span className="inline-flex items-center gap-1 rounded-full bg-slate-100 px-3 py-1">
            <Users aria-hidden="true" className="h-4 w-4" />
            {medida.procesosRegistrados} registrados
          </span>
          <span className="inline-flex items-center gap-1 rounded-full bg-corporativo-amarillo/40 px-3 py-1 text-corporativo-azul">
            {medida.procesosPendientes} pendientes
          </span>
          <span className="inline-flex items-center gap-1 rounded-full bg-corporativo-verde/15 px-3 py-1 text-corporativo-verde">
            <Send aria-hidden="true" className="h-4 w-4" />
            {medida.procesosEnviados} enviados
          </span>
        </div>
      </div>

      {medida.descripcion && <p className="text-sm text-slate-600">{medida.descripcion}</p>}

      <div>
        <div className="h-2 overflow-hidden rounded-full bg-slate-200">
          <div
            className={`h-full rounded-full ${porcentaje >= 100 ? "bg-corporativo-verde" : "bg-corporativo-azul"}`}
            style={{ width: `${porcentaje}%` }}
          />
        </div>
        <p className="mt-1 text-xs text-slate-500">
          {medida.procesosRegistrados} de {medida.procesosAutorizados} procesos registrados
          {faltan > 0 ? ` · faltan ${faltan}` : " · cupo completo"}
        </p>
      </div>

      <div className="space-y-2">
        <h3 className="text-sm font-semibold text-corporativo-azul">Destinos de la medida</h3>
        <ul className="grid gap-3 lg:grid-cols-2">
          {medida.destinos.map((destino) => (
            <li
              key={destino.distribucionId}
              className="rounded-xl border border-corporativo-azul/10 bg-white p-3 text-sm shadow-sm"
            >
              <p className="font-medium text-slate-800">{destino.nombre}</p>
              <p className="text-xs text-slate-500">
                Código <span className="font-mono">{destino.codigo}</span> · {destino.procesosAutorizados} autorizados ·{" "}
                {destino.procesosRegistrados} registrados · {destino.procesosPendientes} pendientes
              </p>
              <p className="mt-2 text-xs text-slate-600">
                {destino.administrador ? (
                  <>
                    <span className="font-medium text-slate-700">
                      {destino.administrador.nombreCompleto}
                    </span>{" "}
                    · {destino.administrador.correoElectronico}
                    {!destino.administrador.activo && (
                      <span className="ml-1 font-medium text-red-600">(inactivo)</span>
                    )}
                  </>
                ) : (
                  <span className="font-medium text-red-600">
                    El Consejo Seccional aún no registra el administrador de este destino.
                  </span>
                )}
              </p>
            </li>
          ))}
        </ul>
      </div>
    </div>
  );
}
