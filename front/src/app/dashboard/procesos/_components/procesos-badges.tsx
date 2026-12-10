import type { VigenciaInfo } from "@/lib/procesos/proceso-formato";
import { getEstadoEnvioLabel } from "@/lib/procesos/proceso-formato";

const VIGENCIA_CLASSES: Record<VigenciaInfo["estado"], string> = {
  futura: "bg-blue-50 text-blue-700",
  vigente: "bg-corporativo-verde/15 text-corporativo-verde",
  por_vencer: "bg-corporativo-amarillo/40 text-corporativo-azul",
  vencida: "bg-red-50 text-red-600",
};

/** Indicador del estado de vigencia de la medida. */
export function VigenciaBadge({ info }: { info: VigenciaInfo }) {
  return (
    <span className={`rounded-full px-2.5 py-0.5 text-xs font-medium ${VIGENCIA_CLASSES[info.estado]}`}>
      {info.etiqueta}
    </span>
  );
}

/** Indicador del estado de envío del proceso. */
export function EstadoEnvioBadge({ estado }: { estado: string }) {
  const esEnviado = estado === "Enviado";
  return (
    <span
      className={`rounded-full px-2.5 py-0.5 text-xs font-medium ${
        esEnviado
          ? "bg-corporativo-verde/15 text-corporativo-verde"
          : "bg-corporativo-amarillo/40 text-corporativo-azul"
      }`}
    >
      {getEstadoEnvioLabel(estado)}
    </span>
  );
}

/** Indicador del tipo de despacho. */
export function TipoDespachoBadge({ esDescongestion }: { esDescongestion: boolean }) {
  return esDescongestion ? (
    <span className="rounded-full bg-corporativo-azul/10 px-2.5 py-0.5 text-xs font-medium text-corporativo-azul">
      De descongestión
    </span>
  ) : (
    <span className="rounded-full bg-slate-100 px-2.5 py-0.5 text-xs font-medium text-slate-600">
      Permanente
    </span>
  );
}
