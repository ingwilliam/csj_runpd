"use client";

import { useActionState, useEffect, type ReactNode } from "react";
import { LoaderCircle, Mail, Save } from "lucide-react";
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
import type {
  OpcionDespachoMedida,
  TipoSolicitudAdministrador,
} from "@/lib/backend/types";
import { buildNombreCompleto } from "@/lib/usuarios/usuario-formato";
import {
  solicitarAdministradorDespachoAction,
  type MedidaActionState,
} from "./actions";
import { Field } from "./medida-form-ui";

const ESTADO_INICIAL: MedidaActionState = { ok: false, message: null };

type SolicitudAdministradorDialogProps = {
  despacho: OpcionDespachoMedida;
  tipo: TipoSolicitudAdministrador;
  onCerrar: () => void;
};

/**
 * Diálogo para solicitar la creación o el cambio del administrador de un despacho.
 * Los datos personales usan los mismos campos del formulario de Usuarios; la contraseña
 * inicial la define el Administrador del sistema.
 */
export function SolicitudAdministradorDialog({
  despacho,
  tipo,
  onCerrar,
}: SolicitudAdministradorDialogProps) {
  const [estado, accion, isPending] = useActionState(
    solicitarAdministradorDespachoAction,
    ESTADO_INICIAL,
  );

  useEffect(() => {
    if (!estado.message) {
      return;
    }
    if (estado.ok) {
      toast.success(estado.message);
      onCerrar();
    }
  }, [estado, onCerrar]);

  const esCambio = tipo === "Cambio";
  const actual = despacho.administrador;
  const prefill = !esCambio && actual !== null && !actual.activo;

  return (
    <Dialog
      open
      onOpenChange={(abierto) => {
        if (!abierto && !isPending) {
          onCerrar();
        }
      }}
    >
      <DialogContent>
        <DialogHeader>
          <span className="mb-1 flex h-10 w-10 items-center justify-center rounded-xl bg-corporativo-amarillo/30 text-corporativo-azul">
            <Mail className="h-5 w-5" />
          </span>
          <DialogTitle>
            {esCambio ? "Solicitar cambio de administrador" : "Solicitar administrador"}
          </DialogTitle>
          <DialogDescription>
            Completa los datos del nuevo administrador. El Administrador del sistema definirá
            la contraseña inicial.
          </DialogDescription>
        </DialogHeader>

        <div className="space-y-2 rounded-xl border border-slate-200 bg-slate-50 p-3 text-sm">
          <p className="text-slate-700">
            <span className="font-medium">Despacho:</span>{" "}
            {`${despacho.codigo} - ${despacho.nombre}`}
          </p>
          <p className="text-slate-700">
            <span className="font-medium">Administrador actual:</span>{" "}
            {actual
              ? `${buildNombreCompleto(actual)} (${actual.correoElectronico})${actual.activo ? "" : " - Inactivo"}`
              : "Sin administrador"}
          </p>
        </div>

        <form action={accion} className="space-y-5">
          <input type="hidden" name="despachoId" value={despacho.id} />
          <input type="hidden" name="tipo" value={tipo} />

          <div className="grid gap-4 sm:grid-cols-2">
            <Field label="Primer nombre" htmlFor="solicitud-primerNombre" required>
              <Input
                id="solicitud-primerNombre"
                name="primerNombre"
                defaultValue={prefill ? actual?.primerNombre ?? "" : ""}
                maxLength={100}
                required
                autoFocus
                disabled={isPending}
                className="h-11"
              />
            </Field>
            <Field label="Segundo nombre" htmlFor="solicitud-segundoNombre">
              <Input
                id="solicitud-segundoNombre"
                name="segundoNombre"
                defaultValue={prefill ? actual?.segundoNombre ?? "" : ""}
                maxLength={100}
                disabled={isPending}
                className="h-11"
              />
            </Field>
            <Field label="Primer apellido" htmlFor="solicitud-primerApellido" required>
              <Input
                id="solicitud-primerApellido"
                name="primerApellido"
                defaultValue={prefill ? actual?.primerApellido ?? "" : ""}
                maxLength={100}
                required
                disabled={isPending}
                className="h-11"
              />
            </Field>
            <Field label="Segundo apellido" htmlFor="solicitud-segundoApellido">
              <Input
                id="solicitud-segundoApellido"
                name="segundoApellido"
                defaultValue={prefill ? actual?.segundoApellido ?? "" : ""}
                maxLength={100}
                disabled={isPending}
                className="h-11"
              />
            </Field>
          </div>

          <Field label="Correo electrónico" htmlFor="solicitud-correoElectronico" required>
            <Input
              id="solicitud-correoElectronico"
              name="correoElectronico"
              type="email"
              defaultValue={prefill ? actual?.correoElectronico ?? "" : ""}
              maxLength={254}
              required
              autoComplete="email"
              disabled={isPending}
              className="h-11"
            />
          </Field>

          {estado.message && !estado.ok && (
            <MessageError>{estado.message}</MessageError>
          )}

          <DialogFooter>
            <DialogClose asChild>
              <Button type="button" variant="outline" disabled={isPending} className="h-11">
                Cancelar
              </Button>
            </DialogClose>
            <Button
              type="submit"
              disabled={isPending}
              className="h-11 bg-corporativo-azul px-6 text-white hover:bg-corporativo-azul/90"
            >
              {isPending ? <LoaderCircle className="animate-spin" /> : <Save />}
              {isPending ? "Enviando..." : "Enviar solicitud"}
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  );
}

/** Mensaje de error del formulario de solicitud. */
function MessageError({ children }: { children: ReactNode }) {
  return (
    <p
      role="alert"
      className="rounded-xl border border-red-200 bg-red-50 px-3 py-2 text-sm text-red-700"
    >
      {children}
    </p>
  );
}
