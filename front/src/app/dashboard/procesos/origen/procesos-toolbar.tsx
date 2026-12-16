"use client";

import { type ChangeEvent, useEffect, useRef, useTransition } from "react";
import { useRouter } from "next/navigation";
import { LoaderCircle, Plus, Search, Send } from "lucide-react";
import { Button } from "@/components/ui/button";
import { Input } from "@/components/ui/input";
import type { MedidaOrigen } from "@/lib/backend/types";
import { buildProcesosHref } from "./procesos-query";

type ProcesosToolbarProps = {
  medida: MedidaOrigen;
  busqueda: string;
  onRegistrar: () => void;
  onEnviar: () => void;
};

/** Cabecera de la medida seleccionada: búsqueda y acciones de registro y envío. */
export function ProcesosToolbar({
  medida,
  busqueda,
  onRegistrar,
  onEnviar,
}: ProcesosToolbarProps) {
  const router = useRouter();
  const inputRef = useRef<HTMLInputElement>(null);
  const timerRef = useRef<number | undefined>(undefined);
  const [isPending, startTransition] = useTransition();

  useEffect(() => {
    const input = inputRef.current;
    if (!input || document.activeElement === input) {
      return;
    }
    if (input.value !== busqueda) {
      input.value = busqueda;
    }
  }, [busqueda]);

  useEffect(() => {
    return () => window.clearTimeout(timerRef.current);
  }, []);

  function manejarCambio(event: ChangeEvent<HTMLInputElement>) {
    window.clearTimeout(timerRef.current);
    const termino = event.target.value.trim();
    if (termino === busqueda) {
      return;
    }

    timerRef.current = window.setTimeout(() => {
      startTransition(() => {
        router.replace(
          buildProcesosHref({
            medidaId: medida.medidaId,
            despachoOrigenId: medida.despachoOrigenId,
            pagina: 1,
            busqueda: termino,
          }),
          { scroll: false },
        );
      });
    }, 350);
  }

  const puedeRegistrar = medida.cupoDisponible > 0;
  const puedeEnviar = medida.procesosPendientes > 0;

  return (
    <div className="space-y-4">
      <header className="flex flex-col gap-4 xl:flex-row xl:items-end xl:justify-between">
        <div className="space-y-1">
          <h2 className="text-lg font-bold text-corporativo-azul">Procesos de la medida</h2>
          <p className="text-xs text-slate-500 sm:text-sm">
            {medida.procesosRegistrados} registrados · {medida.procesosPendientes} pendientes ·{" "}
            {medida.procesosEnviados} enviados · {medida.cupoDisponible} cupos disponibles
          </p>
        </div>

        <div className="flex flex-col gap-3 rounded-xl border border-corporativo-azul/10 bg-[#f8fbff] p-3 sm:flex-row sm:flex-wrap sm:items-center">
          <div className="relative w-full sm:w-72">
            <Search className="pointer-events-none absolute top-1/2 left-3 h-4 w-4 -translate-y-1/2 text-slate-400" />
            <Input
              ref={inputRef}
              type="search"
              maxLength={100}
              defaultValue={busqueda}
              placeholder="Buscar por código o parte"
              aria-label="Buscar procesos"
              aria-busy={isPending}
              onChange={manejarCambio}
              className="h-11 bg-white pr-10 pl-10"
            />
            {isPending && (
              <LoaderCircle
                aria-hidden="true"
                className="absolute top-1/2 right-3 h-4 w-4 -translate-y-1/2 animate-spin text-corporativo-azul"
              />
            )}
          </div>

          <Button
            type="button"
            variant="outline"
            onClick={onEnviar}
            disabled={!puedeEnviar}
            className="h-11 border-corporativo-azul/20 bg-white text-corporativo-azul hover:bg-corporativo-azul/5"
          >
            <Send />
            {puedeEnviar
              ? `Enviar ${medida.procesosPendientes} al destino`
              : "Sin procesos pendientes"}
          </Button>

          <Button
            type="button"
            onClick={onRegistrar}
            disabled={!puedeRegistrar}
            className="h-11 bg-corporativo-azul px-5 text-white hover:bg-corporativo-azul/90"
          >
            <Plus />
            Registrar proceso
          </Button>
        </div>
      </header>

      {!puedeRegistrar && (
        <p className="rounded-xl border border-corporativo-amarillo/60 bg-corporativo-amarillo/20 px-3 py-2 text-sm text-corporativo-azul">
          La medida ya alcanzó el total de procesos autorizados. No se pueden registrar más procesos.
        </p>
      )}
    </div>
  );
}
