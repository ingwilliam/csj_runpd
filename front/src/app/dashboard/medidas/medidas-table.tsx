"use client";

import { motion, useReducedMotion } from "motion/react";
import { Eye, Mail, Pencil, Power, PowerOff, Scale } from "lucide-react";
import { Button } from "@/components/ui/button";
import type { MedidaResumen } from "@/lib/backend/types";
import { formatFechaCreacion } from "@/lib/despachos/despacho-formato";
import { MedidaEstadoBadge, MedidaStatusBadge } from "./medida-badges";

type MedidasTableProps = {
  medidas: MedidaResumen[];
  puedeGestionar: boolean;
  onVer: (medida: MedidaResumen) => void;
  onEditar: (medida: MedidaResumen) => void;
  onNotificar: (medida: MedidaResumen) => void;
  onCambiarActivo: (medida: MedidaResumen) => void;
};

/** Tabla de medidas con las acciones por fila. Editar, notificar y activar/inactivar según el estado. */
export function MedidasTable({ medidas, puedeGestionar, onVer, onEditar, onNotificar, onCambiarActivo }: MedidasTableProps) {
  const shouldReduceMotion = useReducedMotion();

  return (
    <div className="overflow-hidden rounded-2xl border border-corporativo-azul/10 bg-white shadow-sm">
      <ul className="divide-y divide-slate-100">
        {medidas.map((medida, index) => {
          return (
            <motion.li
              key={medida.id}
              initial={shouldReduceMotion ? false : { opacity: 0, x: -12 }}
              animate={{ opacity: 1, x: 0 }}
              transition={{ duration: 0.3, delay: Math.min(index * 0.03, 0.3) }}
              className="grid gap-3 p-4 transition-colors hover:bg-corporativo-azul/5 sm:grid-cols-[minmax(0,2fr)_minmax(0,1.5fr)_auto] sm:items-center"
            >
              <div className="flex min-w-0 items-center gap-3">
                <span
                  aria-hidden="true"
                  className="flex h-10 w-10 shrink-0 items-center justify-center rounded-xl bg-corporativo-azul text-white"
                >
                  <Scale className="h-5 w-5" />
                </span>
                <div className="min-w-0">
                  <p className="truncate font-medium text-slate-800">
                    Acuerdo {medida.acuerdoNumero} de {medida.acuerdoAnio}
                  </p>
                  <p className="truncate text-xs text-slate-500">
                    {medida.consejoSeccionalNombre}
                    {medida.descripcion ? ` · ${medida.descripcion}` : ""}
                  </p>
                </div>
              </div>

              <div className="flex flex-wrap items-center gap-2 text-sm text-slate-600">
                <span>
                  {formatFecha(medida.fechaInicio)} – {formatFecha(medida.fechaFin)}
                </span>
                <span className="rounded-full bg-slate-100 px-2 py-0.5 text-xs text-slate-600">
                  {medida.totalDistribuciones} distribución{medida.totalDistribuciones === 1 ? "" : "es"}
                </span>
                <MedidaEstadoBadge estado={medida.estado} />
                <MedidaStatusBadge activo={medida.activo} />
              </div>

              <div className="flex flex-wrap items-center gap-2 sm:justify-end">
                <span className="text-sm text-slate-500">{formatFechaCreacion(medida.fechaRegistroUtc)}</span>
                <Button type="button" variant="outline" size="sm" onClick={() => onVer(medida)}>
                  <Eye />
                  Ver
                </Button>
                {puedeGestionar && !medida.activo && (
                  <>
                    <Button type="button" variant="outline" size="sm" onClick={() => onEditar(medida)}>
                      <Pencil />
                      Editar
                    </Button>
                    {medida.estado === "Creada" && (
                      <Button
                        type="button"
                        variant="outline"
                        size="sm"
                        onClick={() => onNotificar(medida)}
                        className="text-corporativo-azul hover:text-corporativo-azul/90"
                      >
                        <Mail />
                        Notificar
                      </Button>
                    )}
                  </>
                )}
                {puedeGestionar && (
                  <Button
                    type="button"
                    variant="ghost"
                    size="icon-sm"
                    title={
                      medida.activo
                        ? `Inactivar ${medida.acuerdoNumero}`
                        : `Activar ${medida.acuerdoNumero}`
                    }
                    aria-label={
                      medida.activo
                        ? `Inactivar ${medida.acuerdoNumero}`
                        : `Activar ${medida.acuerdoNumero}`
                    }
                    onClick={() => onCambiarActivo(medida)}
                    className={
                      medida.activo
                        ? "text-red-600 hover:bg-red-50 hover:text-red-700"
                        : "text-corporativo-verde hover:bg-corporativo-verde/10 hover:text-corporativo-verde"
                    }
                  >
                    {medida.activo ? <PowerOff /> : <Power />}
                  </Button>
                )}
              </div>
            </motion.li>
          );
        })}
      </ul>
    </div>
  );
}

/** Convierte una fecha AAAA-MM-DD a formato día/mes/año para mostrarla. */
function formatFecha(fecha: string): string {
  const [anio, mes, dia] = fecha.split("-");
  return `${dia}/${mes}/${anio}`;
}
