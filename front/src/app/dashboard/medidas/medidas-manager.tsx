"use client";

import { useCallback, useState, useTransition } from "react";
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
import { anularMedidaAction, obtenerMedidaAction } from "./actions";
import { MedidaDetailDialog } from "./medida-detail-dialog";
import { MedidaFormDialog } from "./medida-form-dialog";
import { MedidasPagination } from "./medidas-pagination";
import { MedidasTable } from "./medidas-table";
import { MedidasToolbar } from "./medidas-toolbar";

type Dialogo =
  | { tipo: "crear" }
  | { tipo: "detalle"; medida: MedidaResumen }
  | { tipo: "editar"; medida: MedidaDetalle };

type MedidasManagerProps = {
  medidas: MedidasPaginadas;
  /** Opciones para registrar medidas. Es `null` si el usuario no es Administrador del Consejo Seccional. */
  opciones: OpcionesMedidas | null;
  busqueda: string;
  estado: EstadoFiltroMedidas;
};

/**
 * Gestión de medidas: cabecera con búsqueda, filtros y alta, listado paginado y diálogos de detalle, edición y anulación.
 * Editar, anular y registrar solo se ofrecen cuando hay opciones, es decir, al Administrador del Consejo Seccional.
 */
export function MedidasManager({ medidas, opciones, busqueda, estado }: MedidasManagerProps) {
  const puedeGestionar = opciones !== null;
  const [dialogo, setDialogo] = useState<Dialogo | null>(null);
  const [medidaAAnular, setMedidaAAnular] = useState<MedidaResumen | null>(null);
  const [, startTransition] = useTransition();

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

  // Anula la medida confirmada y muestra el resultado.
  function confirmarAnulacion() {
    const medida = medidaAAnular;
    setMedidaAAnular(null);
    if (!medida) {
      return;
    }

    startTransition(async () => {
      const resultado = await anularMedidaAction(medida.id);
      if (resultado.message) {
        if (resultado.ok) {
          toast.success(resultado.message);
        } else {
          toast.error(resultado.message);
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
        totalAnuladas={medidas.totalAnuladas}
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
          onAnular={setMedidaAAnular}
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
          onCerrar={cerrarDialogo}
        />
      )}
      {opciones && dialogo?.tipo === "editar" && (
        <MedidaFormDialog opciones={opciones} medida={dialogo.medida} onCerrar={cerrarDialogo} />
      )}

      <AlertDialog
        open={medidaAAnular !== null}
        onOpenChange={(abierto) => {
          if (!abierto) {
            setMedidaAAnular(null);
          }
        }}
      >
        <AlertDialogContent>
          <AlertDialogHeader>
            <AlertDialogTitle>¿Anular la medida?</AlertDialogTitle>
            <AlertDialogDescription>
              {medidaAAnular
                ? `La medida del acuerdo ${medidaAAnular.acuerdoNumero} de ${medidaAAnular.acuerdoAnio} quedará anulada y no podrá editarse.`
                : ""}
            </AlertDialogDescription>
          </AlertDialogHeader>
          <AlertDialogFooter>
            <AlertDialogCancel>Cancelar</AlertDialogCancel>
            <AlertDialogAction
              onClick={confirmarAnulacion}
              className="bg-red-600 text-white hover:bg-red-700"
            >
              Anular medida
            </AlertDialogAction>
          </AlertDialogFooter>
        </AlertDialogContent>
      </AlertDialog>
    </div>
  );
}
