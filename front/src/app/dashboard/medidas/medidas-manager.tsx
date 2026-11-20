"use client";

import { useCallback, useState, useTransition } from "react";
import { LoaderCircle } from "lucide-react";
import { toast } from "sonner";
import {
  AlertDialog,
  AlertDialogAction,
  AlertDialogCancel,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogFooter,
  AlertDialogHeader,
  AlertDialogTitle,
} from "@/components/ui/alert-dialog";
import type {
  EstadoFiltroMedidas,
  MedidaDetalle,
  MedidasPaginadas,
  MedidaResumen,
  OpcionesMedidas,
} from "@/lib/backend/types";
import { cambiarActivoMedidaAction, notificarMedidaAction, obtenerMedidaAction } from "./actions";
import { MedidaDetailDialog } from "./medida-detail-dialog";
import { MedidaFormDialog } from "./medida-form-dialog";
import { MedidasPagination } from "./medidas-pagination";
import { MedidasTable } from "./medidas-table";
import { MedidasToolbar } from "./medidas-toolbar";

type Dialogo =
  | { tipo: "crear" }
  | { tipo: "detalle"; medida: MedidaResumen }
  | { tipo: "editar"; medida: MedidaDetalle };

type ConfirmacionActivo = {
  medida: MedidaResumen;
  activo: boolean;
};

// Solo se necesitan estos datos para confirmar la notificación; los aportan el listado y el detalle.
type ConfirmacionNotificacion = {
  medida: Pick<MedidaResumen, "id" | "acuerdoNumero" | "acuerdoAnio">;
};

type MedidasManagerProps = {
  medidas: MedidasPaginadas;
  /** Opciones para registrar medidas. Es `null` si el usuario no es Administrador del Consejo Seccional. */
  opciones: OpcionesMedidas | null;
  busqueda: string;
  estado: EstadoFiltroMedidas;
};

/**
 * Gestión de medidas: cabecera con búsqueda, filtros y alta, listado paginado y diálogos de detalle, edición y activación/inactivación.
 * Editar, activar, inactivar y registrar solo se ofrecen cuando hay opciones, es decir, al Administrador del Consejo Seccional.
 */
export function MedidasManager({ medidas, opciones, busqueda, estado }: MedidasManagerProps) {
  const puedeGestionar = opciones !== null;
  const [dialogo, setDialogo] = useState<Dialogo | null>(null);
  const [confirmacion, setConfirmacion] = useState<ConfirmacionActivo | null>(null);
  const [confirmacionNotificacion, setConfirmacionNotificacion] = useState<ConfirmacionNotificacion | null>(null);
  const [isPending, startTransition] = useTransition();

  const cerrarDialogo = useCallback(() => setDialogo(null), []);

  // Carga el detalle antes de abrir el formulario de edición, porque necesita distribuciones y administradores.
  async function abrirEdicion(medida: MedidaResumen) {
    const resultado = await obtenerMedidaAction(medida.id);
    if (!resultado.ok) {
      toast.error(resultado.message);
      return;
    }

    setDialogo({ tipo: "editar", medida: resultado.medida });
  }

  // Solicita cambiar el estado activo de una medida.
  function solicitarCambioActivo(medida: MedidaResumen) {
    setConfirmacion({ medida, activo: !medida.activo });
  }

  // Confirma el cambio de estado activo y muestra el resultado.
  function confirmarCambioActivo() {
    if (!confirmacion) {
      return;
    }

    const { medida, activo } = confirmacion;
    setConfirmacion(null);

    startTransition(async () => {
      const resultadoAccion = await cambiarActivoMedidaAction(medida.id, activo);
      if (resultadoAccion.message) {
        if (resultadoAccion.ok) {
          toast.success(resultadoAccion.message);
        } else {
          toast.error(resultadoAccion.message);
        }
      }
    });
  }

  // Solicita notificar una medida.
  function solicitarNotificacion(medida: ConfirmacionNotificacion["medida"]) {
    setConfirmacionNotificacion({ medida });
  }

  // Confirma la notificación y muestra el resultado.
  function confirmarNotificacion() {
    if (!confirmacionNotificacion) {
      return;
    }

    const { medida } = confirmacionNotificacion;
    setConfirmacionNotificacion(null);

    startTransition(async () => {
      const resultadoAccion = await notificarMedidaAction(medida.id, false);
      if (resultadoAccion.message) {
        if (resultadoAccion.ok) {
          toast.success(resultadoAccion.message);
        } else {
          toast.error(resultadoAccion.message);
        }
      }
    });
  }

  return (
    <div className="space-y-4">
      <MedidasToolbar
        busqueda={busqueda}
        estado={estado}
        totalMedidas={medidas.totalMedidas}
        totalCreadas={medidas.totalCreadas}
        totalNotificadas={medidas.totalNotificadas}
        totalInactivas={medidas.totalInactivas}
        puedeGestionar={puedeGestionar}
        onNuevaMedida={() => setDialogo({ tipo: "crear" })}
      />

      {medidas.items.length === 0 ? (
        <p className="rounded-2xl border border-dashed border-corporativo-azul/30 bg-white p-6 text-center text-slate-600">
          {medidas.totalMedidas === 0
            ? "Aún no hay medidas registradas."
            : medidas.total === 0
              ? "No se encontraron medidas con ese criterio."
              : "Esta página no tiene resultados."}
        </p>
      ) : (
        <MedidasTable
          medidas={medidas.items}
          puedeGestionar={puedeGestionar}
          onVer={(medida) => setDialogo({ tipo: "detalle", medida })}
          onEditar={abrirEdicion}
          onNotificar={solicitarNotificacion}
          onCambiarActivo={solicitarCambioActivo}
        />
      )}

      <MedidasPagination
        pagina={medidas.pagina}
        tamano={medidas.tamano}
        total={medidas.total}
        totalPaginas={medidas.totalPaginas}
        busqueda={busqueda}
        estado={estado}
      />

      {opciones && dialogo?.tipo === "crear" && (
        <MedidaFormDialog opciones={opciones} onCerrar={cerrarDialogo} />
      )}
      {dialogo?.tipo === "detalle" && (
        <MedidaDetailDialog
          medidaId={dialogo.medida.id}
          puedeEditar={puedeGestionar}
          onEditar={(medida) => setDialogo({ tipo: "editar", medida })}
          onNotificar={(medida) => setConfirmacionNotificacion({ medida })}
          onCerrar={cerrarDialogo}
        />
      )}
      {opciones && dialogo?.tipo === "editar" && (
        <MedidaFormDialog opciones={opciones} medida={dialogo.medida} onCerrar={cerrarDialogo} />
      )}

      <AlertDialog
        open={confirmacion !== null}
        onOpenChange={(abierto) => {
          if (!abierto && !isPending) {
            setConfirmacion(null);
          }
        }}
      >
        <AlertDialogContent>
          <AlertDialogHeader>
            <AlertDialogTitle>
              {confirmacion?.activo ? "¿Activar la medida?" : "¿Inactivar la medida?"}
            </AlertDialogTitle>
            <AlertDialogDescription>
              {confirmacion &&
                (confirmacion.activo
                  ? `${confirmacion.medida.acuerdoNumero} de ${confirmacion.medida.acuerdoAnio} volverá a estar disponible en el listado.`
                  : `${confirmacion.medida.acuerdoNumero} de ${confirmacion.medida.acuerdoAnio} dejará de estar disponible, pero sus datos se conservan.`)}
            </AlertDialogDescription>
          </AlertDialogHeader>
          <AlertDialogFooter>
            <AlertDialogCancel disabled={isPending}>Cancelar</AlertDialogCancel>
            <AlertDialogAction
              disabled={isPending}
              onClick={(event) => {
                event.preventDefault();
                confirmarCambioActivo();
              }}
              className={
                confirmacion?.activo
                  ? undefined
                  : "bg-red-600 text-white hover:bg-red-700 focus-visible:ring-red-300"
              }
            >
              {isPending && <LoaderCircle className="animate-spin" />}
              {confirmacion?.activo ? "Sí, activar" : "Sí, inactivar"}
            </AlertDialogAction>
          </AlertDialogFooter>
        </AlertDialogContent>
      </AlertDialog>

      <AlertDialog
        open={confirmacionNotificacion !== null}
        onOpenChange={(abierto) => {
          if (!abierto && !isPending) {
            setConfirmacionNotificacion(null);
          }
        }}
      >
        <AlertDialogContent>
          <AlertDialogHeader>
            <AlertDialogTitle>¿Notificar la medida?</AlertDialogTitle>
            <AlertDialogDescription>
              {confirmacionNotificacion &&
                `Se enviará un correo a cada despacho involucrado en la medida ${confirmacionNotificacion.medida.acuerdoNumero} de ${confirmacionNotificacion.medida.acuerdoAnio} con su participación en el plan de distribución.`}
            </AlertDialogDescription>
          </AlertDialogHeader>
          <AlertDialogFooter>
            <AlertDialogCancel disabled={isPending}>Cancelar</AlertDialogCancel>
            <AlertDialogAction
              disabled={isPending}
              onClick={(event) => {
                event.preventDefault();
                confirmarNotificacion();
              }}
              className="bg-corporativo-azul text-white hover:bg-corporativo-azul/90 focus-visible:ring-corporativo-azul/30"
            >
              {isPending && <LoaderCircle className="animate-spin" />}
              Sí, notificar
            </AlertDialogAction>
          </AlertDialogFooter>
        </AlertDialogContent>
      </AlertDialog>
    </div>
  );
}
