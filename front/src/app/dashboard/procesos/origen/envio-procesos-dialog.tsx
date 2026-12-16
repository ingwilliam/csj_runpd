"use client";

import { useActionState, useEffect, useState } from "react";
import { LoaderCircle, Send } from "lucide-react";
import { toast } from "sonner";
import { Button } from "@/components/ui/button";
import {
  Dialog,
  DialogClose,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import { Input } from "@/components/ui/input";
import type { MedidaOrigen, Proceso } from "@/lib/backend/types";
import { enviarProcesosAction, type ProcesoActionState } from "./actions";
import { Field, FormSection, MensajeError, SelectField } from "./proceso-form-ui";

const ESTADO_INICIAL: ProcesoActionState = { ok: false, message: null };

type EnvioProcesosDialogProps = {
  medida: MedidaOrigen;
  pendientes: Proceso[];
  onCerrar: () => void;
  onEnviado: () => void;
};

/** Diálogo para enviar un lote de procesos pendientes a un despacho destino. */
export function EnvioProcesosDialog({
  medida,
  pendientes,
  onCerrar,
  onEnviado,
}: EnvioProcesosDialogProps) {
  const destinos = medida.destinos.filter((destino) =>
    pendientes.some((proceso) => proceso.distribucionId === destino.distribucionId),
  );
  const [distribucionId, setDistribucionId] = useState(
    destinos[0]?.distribucionId ?? "",
  );
  const [seleccionados, setSeleccionados] = useState<Set<string>>(
    () => new Set(pendientesPara(destinos[0]?.distribucionId ?? "", pendientes).map((proceso) => proceso.id)),
  );
  const [nota, setNota] = useState("");
  const [estado, accion, isPending] = useActionState(enviarProcesosAction, ESTADO_INICIAL);

  const destinoSeleccionado = destinos.find(
    (destino) => destino.distribucionId === distribucionId,
  );
  const procesosDestino = pendientesPara(distribucionId, pendientes);
  const administradorValidado = destinoSeleccionado?.administrador?.activo
    ? destinoSeleccionado.administrador
    : null;
  const administradorValido = administradorValidado !== null;
  const todosSeleccionados =
    procesosDestino.length > 0 && procesosDestino.every((proceso) => seleccionados.has(proceso.id));
  const puedeEnviar =
    !isPending && seleccionados.size > 0 && administradorValido && procesosDestino.length > 0;

  useEffect(() => {
    if (!estado.message) {
      return;
    }
    if (estado.ok) {
      toast.success(estado.message);
      onEnviado();
      return;
    }
    toast.error(estado.message);
  }, [estado, onEnviado]);

  function cambiarDestino(nuevoDestinoId: string) {
    setDistribucionId(nuevoDestinoId);
    setSeleccionados(new Set(pendientesPara(nuevoDestinoId, pendientes).map((proceso) => proceso.id)));
  }

  function alternarProceso(id: string) {
    setSeleccionados((actuales) => {
      const siguientes = new Set(actuales);
      if (siguientes.has(id)) {
        siguientes.delete(id);
      } else {
        siguientes.add(id);
      }
      return siguientes;
    });
  }

  function alternarTodos() {
    setSeleccionados(
      todosSeleccionados
        ? new Set()
        : new Set(procesosDestino.map((proceso) => proceso.id)),
    );
  }

  return (
    <Dialog
      open
      onOpenChange={(nuevoEstado) => {
        if (!nuevoEstado && !isPending) {
          onCerrar();
        }
      }}
    >
      <DialogContent className="max-h-[90vh] overflow-y-auto sm:max-w-3xl">
        <DialogHeader>
          <span className="mb-1 flex h-10 w-10 items-center justify-center rounded-xl bg-corporativo-verde/15 text-corporativo-verde">
            <Send className="h-5 w-5" />
          </span>
          <DialogTitle>Enviar procesos al despacho destino</DialogTitle>
          <DialogDescription>
            Seleccione los procesos pendientes que se enviarán dentro de la medida. Puede enviar
            un lote parcial y continuar con el resto después.
          </DialogDescription>
        </DialogHeader>

        <form action={accion} className="space-y-5">
          <input type="hidden" name="medidaId" value={medida.medidaId} />
          <input type="hidden" name="despachoOrigenId" value={medida.despachoOrigenId} />

          <FormSection titulo="Destino">
            {destinos.length > 1 ? (
              <Field label="Despacho destino" htmlFor="envio-destino" required>
                <SelectField
                  id="envio-destino"
                  name="DistribucionId"
                  value={distribucionId}
                  onChange={(evento) => cambiarDestino(evento.target.value)}
                  disabled={isPending}
                  required
                >
                  {destinos.map((destino) => (
                    <option key={destino.distribucionId} value={destino.distribucionId}>
                      {destino.codigo} - {destino.nombre}
                    </option>
                  ))}
                </SelectField>
              </Field>
            ) : (
              <input type="hidden" name="DistribucionId" value={distribucionId} />
            )}

            <div className="rounded-xl border border-slate-200 bg-slate-50 p-3 text-sm">
              <p className="font-medium text-slate-800">
                {destinoSeleccionado?.codigo} - {destinoSeleccionado?.nombre}
              </p>
              {administradorValidado ? (
                <p className="mt-1 text-slate-600">
                  {administradorValidado.nombreCompleto} · {administradorValidado.correoElectronico}
                </p>
              ) : (
                <p className="mt-1 font-medium text-red-600">
                  El Consejo Seccional aún no registra un administrador activo para este destino.
                  No es posible enviar hasta que lo registre.
                </p>
              )}
              <p className="mt-1 text-xs text-slate-500">
                Con copia a los administradores del Consejo Seccional de{" "}
                {medida.consejoSeccionalNombre}.
              </p>
            </div>
          </FormSection>

          <FormSection titulo={`Procesos pendientes (${procesosDestino.length})`}>
            <div className="flex items-center justify-between gap-3 rounded-lg border border-slate-200 bg-white px-3 py-2">
              <label className="flex items-center gap-2 text-sm font-medium text-slate-700">
                <input
                  type="checkbox"
                  checked={todosSeleccionados}
                  onChange={alternarTodos}
                  disabled={isPending}
                  className="h-4 w-4 accent-corporativo-azul"
                />
                Seleccionar todos
              </label>
              <span className="text-xs text-slate-500">
                {seleccionados.size} de {procesosDestino.length} seleccionado(s)
              </span>
            </div>

            <ul className="divide-y divide-slate-100 rounded-xl border border-slate-200 bg-white">
              {procesosDestino.map((proceso) => (
                <li key={proceso.id} className="flex items-start gap-3 p-3 text-sm">
                  <input
                    type="checkbox"
                    name="ProcesoIds"
                    value={proceso.id}
                    checked={seleccionados.has(proceso.id)}
                    onChange={() => alternarProceso(proceso.id)}
                    disabled={isPending}
                    className="mt-1 h-4 w-4 accent-corporativo-azul"
                  />
                  <div className="min-w-0 flex-1">
                    <p className="font-mono font-semibold text-corporativo-azul">{proceso.codigo}</p>
                    <p className="text-xs text-slate-500">
                      {proceso.demandantes.map((parte) => parte.nombreCompleto).join(", ")}{" "}
                      <span className="text-slate-400">vs</span>{" "}
                      {proceso.demandados.map((parte) => parte.nombreCompleto).join(", ")}
                    </p>
                    <p className="mt-1 text-xs text-slate-600">{proceso.estadoProceso}</p>
                  </div>
                </li>
              ))}
            </ul>

            <p className="rounded-xl border border-corporativo-amarillo/60 bg-corporativo-amarillo/20 px-3 py-2 text-sm text-corporativo-azul">
              Una vez enviados, los procesos no se podrán editar ni eliminar.
            </p>
          </FormSection>

          <Field label="Nota para el despacho destino" htmlFor="envio-nota" hint="Opcional. Máximo 500 caracteres.">
            <Input
              id="envio-nota"
              name="Nota"
              value={nota}
              onChange={(evento) => setNota(evento.target.value)}
              maxLength={500}
              disabled={isPending}
              placeholder="Ej: procesos priorizados por antigüedad"
              className="h-11 bg-white"
            />
          </Field>

          {estado.message && !estado.ok && <MensajeError>{estado.message}</MensajeError>}

          <DialogFooter>
            <DialogClose asChild>
              <Button type="button" variant="outline" disabled={isPending} className="h-11">
                Cancelar
              </Button>
            </DialogClose>
            <Button
              type="submit"
              disabled={!puedeEnviar}
              className="h-11 bg-corporativo-azul px-6 text-white hover:bg-corporativo-azul/90"
            >
              {isPending ? <LoaderCircle className="animate-spin" /> : <Send />}
              {isPending ? "Enviando…" : `Enviar ${seleccionados.size} proceso(s)`}
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  );
}

function pendientesPara(distribucionId: string, pendientes: Proceso[]): Proceso[] {
  return pendientes.filter((proceso) => proceso.distribucionId === distribucionId);
}
