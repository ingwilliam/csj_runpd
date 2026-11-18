"use client";

import { motion, useReducedMotion } from "motion/react";
import { Ban, Eye, Pencil, Scale } from "lucide-react";
import { Button } from "@/components/ui/button";
import type { MedidaResumen } from "@/lib/backend/types";
import { formatFechaCreacion } from "@/lib/despachos/despacho-formato";

type MedidasTableProps = {
  medidas: MedidaResumen[];
  puedeGestionar: boolean;
  onVer: (medida: MedidaResumen) => void;
  onEditar: (medida: MedidaResumen) => void;
  onAnular: (medida: MedidaResumen) => void;
};

/** Tabla de medidas con las acciones por fila. Editar y anular solo aparecen si la medida no está anulada. */
export function MedidasTable({ medidas, puedeGestionar, onVer, onEditar, onAnular }: MedidasTableProps) {
  const shouldReduceMotion = useReducedMotion();

  return (
    <div className="overflow-hidden rounded-2xl border border-corporativo-azul/10 bg-white shadow-sm">
      <ul className="divide-y divide-slate-100">
        {medidas.map((medida, index) => {
          const anulada = medida.estado === "Anulada";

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
                <span
                  className={
                    anulada
                      ? "rounded-full bg-red-100 px-2 py-0.5 text-xs font-medium text-red-700"
                      : "rounded-full bg-emerald-100 px-2 py-0.5 text-xs font-medium text-emerald-700"
                  }
                >
                  {medida.estado}
                </span>
              </div>

              <div className="flex flex-wrap items-center gap-2 sm:justify-end">
                <span className="text-sm text-slate-500">{formatFechaCreacion(medida.fechaRegistroUtc)}</span>
                <Button type="button" variant="outline" size="sm" onClick={() => onVer(medida)}>
                  <Eye />
                  Ver
                </Button>
                {puedeGestionar && !anulada && (
                  <>
                    <Button type="button" variant="outline" size="sm" onClick={() => onEditar(medida)}>
                      <Pencil />
                      Editar
                    </Button>
                    <Button
                      type="button"
                      variant="outline"
                      size="sm"
                      onClick={() => onAnular(medida)}
                      className="text-red-600 hover:text-red-700"
                    >
                      <Ban />
                      Anular
                    </Button>
                  </>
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
