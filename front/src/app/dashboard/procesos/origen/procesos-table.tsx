"use client";

import { ExternalLink, Eye, Pencil, Trash2 } from "lucide-react";
import { Button } from "@/components/ui/button";
import type { Proceso } from "@/lib/backend/types";
import {
  formatFecha,
  formatFechaHoraUtc,
  getDiasDesdeTexto,
} from "@/lib/procesos/proceso-formato";
import { EstadoEnvioBadge } from "../_components/procesos-badges";

type ProcesosTableProps = {
  procesos: Proceso[];
  onVer: (proceso: Proceso) => void;
  onEditar: (proceso: Proceso) => void;
  onEliminar: (proceso: Proceso) => void;
};

/** Tabla de procesos registrados en la medida seleccionada. */
export function ProcesosTable({
  procesos,
  onVer,
  onEditar,
  onEliminar,
}: ProcesosTableProps) {
  return (
    <div className="overflow-x-auto rounded-2xl border border-corporativo-azul/10 bg-white shadow-sm">
      <table className="w-full min-w-[980px] border-collapse text-left text-sm">
        <thead>
          <tr className="border-b border-corporativo-azul/10 bg-[#f8fbff] text-[11px] tracking-wide text-slate-500 uppercase">
            <th className="px-4 py-3 font-semibold">Código</th>
            <th className="px-4 py-3 font-semibold">Partes</th>
            <th className="px-4 py-3 font-semibold">Estado del proceso</th>
            <th className="px-4 py-3 font-semibold">Última actuación</th>
            <th className="px-4 py-3 font-semibold">Link</th>
            <th className="px-4 py-3 font-semibold">Estado de envío</th>
            <th className="px-4 py-3 text-right font-semibold">Acciones</th>
          </tr>
        </thead>
        <tbody className="divide-y divide-slate-100">
          {procesos.map((proceso) => {
            const pendiente = proceso.estadoEnvio === "Pendiente";
            return (
              <tr key={proceso.id} className="align-top transition-colors hover:bg-corporativo-azul/5">
                <td className="px-4 py-3">
                  <button
                    type="button"
                    onClick={() => onVer(proceso)}
                    className="font-mono font-semibold text-corporativo-azul hover:underline"
                    title="Ver detalle del proceso"
                  >
                    {proceso.codigo}
                  </button>
                  <p className="mt-1 text-xs text-slate-500">
                    Destino: {proceso.despachoDestinoCodigo}
                  </p>
                </td>
                <td className="px-4 py-3 text-xs text-slate-600">
                  <p>
                    <span className="font-semibold text-slate-700">Dte.</span>{" "}
                    {proceso.demandantes.map((parte) => parte.nombreCompleto).join(", ")}
                  </p>
                  <p className="mt-1">
                    <span className="font-semibold text-slate-700">Ddo.</span>{" "}
                    {proceso.demandados.map((parte) => parte.nombreCompleto).join(", ")}
                  </p>
                </td>
                <td className="px-4 py-3 text-slate-700">{proceso.estadoProceso}</td>
                <td className="px-4 py-3 whitespace-nowrap">
                  <p className="text-slate-700">{formatFecha(proceso.fechaUltimaActuacion)}</p>
                  <p className="text-xs text-slate-500">{getDiasDesdeTexto(proceso.fechaUltimaActuacion)}</p>
                </td>
                <td className="px-4 py-3">
                  {proceso.linkProceso ? (
                    <a
                      href={proceso.linkProceso}
                      target="_blank"
                      rel="noopener noreferrer"
                      className="inline-flex items-center gap-1 text-corporativo-azul hover:underline"
                    >
                      Abrir
                      <ExternalLink aria-hidden="true" className="h-3.5 w-3.5" />
                    </a>
                  ) : (
                    <span className="text-slate-400">—</span>
                  )}
                </td>
                <td className="px-4 py-3">
                  <EstadoEnvioBadge estado={proceso.estadoEnvio} />
                  {proceso.fechaEnvioUtc && (
                    <p className="mt-1 text-xs text-slate-500">
                      {formatFechaHoraUtc(proceso.fechaEnvioUtc)}
                    </p>
                  )}
                </td>
                <td className="px-4 py-3">
                  <div className="flex flex-wrap justify-end gap-1">
                    <Button
                      type="button"
                      variant="ghost"
                      size="icon-sm"
                      title="Ver detalle"
                      aria-label={`Ver detalle del proceso ${proceso.codigo}`}
                      onClick={() => onVer(proceso)}
                    >
                      <Eye />
                    </Button>
                    <Button
                      type="button"
                      variant="ghost"
                      size="icon-sm"
                      title="Editar proceso"
                      aria-label={`Editar proceso ${proceso.codigo}`}
                      disabled={!pendiente}
                      onClick={() => onEditar(proceso)}
                      className="text-corporativo-azul hover:bg-corporativo-azul/5"
                    >
                      <Pencil />
                    </Button>
                    <Button
                      type="button"
                      variant="ghost"
                      size="icon-sm"
                      title="Eliminar proceso"
                      aria-label={`Eliminar proceso ${proceso.codigo}`}
                      disabled={!pendiente}
                      onClick={() => onEliminar(proceso)}
                      className="text-red-600 hover:bg-red-50 hover:text-red-700"
                    >
                      <Trash2 />
                    </Button>
                  </div>
                </td>
              </tr>
            );
          })}
        </tbody>
      </table>
    </div>
  );
}
