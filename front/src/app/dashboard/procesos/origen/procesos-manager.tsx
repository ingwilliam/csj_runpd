"use client";

import { useState, useTransition, type ReactNode } from "react";
import { useRouter } from "next/navigation";
import { ClipboardList } from "lucide-react";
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
  CatalogosProcesos,
  DespachoProceso,
  MedidaOrigen,
  ProcesosPaginados,
  Proceso,
} from "@/lib/backend/types";
import { DashboardSummaryCard } from "../../dashboard-summary-card";
import { ProcesosDespachoCard } from "../_components/procesos-despacho-card";
import { ProcesosMedidaResumen } from "../_components/procesos-medida-resumen";
import { eliminarProcesoAction, obtenerProcesosPendientesAction } from "./actions";
import { EnvioProcesosDialog } from "./envio-procesos-dialog";
import { ProcesoDetailDialog } from "./proceso-detail-dialog";
import { ProcesoFormDialog } from "./proceso-form-dialog";
import { ProcesosPagination } from "./procesos-pagination";
import { buildProcesosHref, getSeleccionKey } from "./procesos-query";
import { ProcesosTable } from "./procesos-table";
import { ProcesosToolbar } from "./procesos-toolbar";

type Dialogo =
  | { tipo: "crear" }
  | { tipo: "editar"; proceso: Proceso }
  | { tipo: "detalle"; procesoId: string }
  | { tipo: "envio"; pendientes: Proceso[] };

type ProcesosManagerProps = {
  despachos: DespachoProceso[];
  medidas: MedidaOrigen[];
  catalogos: CatalogosProcesos;
  procesos: ProcesosPaginados | null;
  seleccion: { medidaId: string; despachoOrigenId: string } | null;
  busqueda: string;
  consejoSeccionalUsuarioNombre: string | null;
};

/** Gestión de procesos del despacho origen. */
export function ProcesosManager({
  despachos,
  medidas,
  catalogos,
  procesos,
  seleccion,
  busqueda,
  consejoSeccionalUsuarioNombre,
}: ProcesosManagerProps) {
  const router = useRouter();
  const [dialogo, setDialogo] = useState<Dialogo | null>(null);
  const [procesoEliminar, setProcesoEliminar] = useState<Proceso | null>(null);
  const [isPending, startTransition] = useTransition();

  const medidaSeleccionada = procesos?.medida
    ?? medidas.find(
      (medida) =>
        medida.medidaId === seleccion?.medidaId
        && medida.despachoOrigenId === seleccion?.despachoOrigenId,
    );

  const seleccionKey = seleccion
    ? getSeleccionKey(seleccion.medidaId, seleccion.despachoOrigenId)
    : "";

  function seleccionarMedida(valor: string) {
    const [medidaId, despachoOrigenId] = valor.split("|");
    if (!medidaId || !despachoOrigenId) {
      return;
    }

    setDialogo(null);
    startTransition(() => {
      router.replace(
        buildProcesosHref({
          medidaId,
          despachoOrigenId,
          pagina: 1,
          busqueda: "",
        }),
        { scroll: false },
      );
    });
  }

  function abrirEnvio() {
    if (!medidaSeleccionada) {
      return;
    }

    startTransition(async () => {
      const resultado = await obtenerProcesosPendientesAction(
        medidaSeleccionada.medidaId,
        medidaSeleccionada.despachoOrigenId,
      );
      if (!resultado.ok) {
        toast.error(resultado.message);
        return;
      }
      if (resultado.procesos.length === 0) {
        toast.info("La medida no tiene procesos pendientes de envío.");
        return;
      }
      setDialogo({ tipo: "envio", pendientes: resultado.procesos });
    });
  }

  function confirmarEliminacion() {
    if (!procesoEliminar) {
      return;
    }

    const proceso = procesoEliminar;
    startTransition(async () => {
      const resultado = await eliminarProcesoAction(proceso.id);
      if (resultado.ok) {
        toast.success(resultado.message ?? "El proceso se eliminó correctamente.");
        setProcesoEliminar(null);
        return;
      }
      toast.error(resultado.message ?? "No se pudo eliminar el proceso.");
    });
  }

  const despachoSeleccionado = medidaSeleccionada?.despachoOrigen
    ?? (despachos.length === 1 ? despachos[0] : undefined);
  const sinDespachoOrigen = despachos.length === 0;
  const sinMedidasHabilitadas = !sinDespachoOrigen && medidas.length === 0;

  return (
    <div className="space-y-6">
      <DashboardSummaryCard
        icon={<ClipboardList className="h-7 w-7" />}
        title="Registro de procesos de descongestión"
        subtitle="Seleccione la medida, registre los procesos con sus partes y envíelos al despacho destino. Puede realizar envíos parciales y continuar con el resto después."
        allowWrap
        context={
          <ProcesosDespachoCard
            despachos={despachos}
            seleccionado={despachoSeleccionado}
            consejoSeccionalNombre={
              medidaSeleccionada?.consejoSeccionalNombre
              ?? consejoSeccionalUsuarioNombre
              ?? undefined
            }
          />
        }
      />

      <section className="space-y-4 rounded-2xl border border-corporativo-azul/10 bg-white p-5 shadow-sm">
        <SectionTitle numero="1" titulo="Seleccione la medida de descongestión" />

        <select
          value={seleccionKey}
          onChange={(evento) => seleccionarMedida(evento.target.value)}
          disabled={medidas.length === 0 || isPending}
          className="h-11 w-full max-w-xl rounded-xl border border-corporativo-azul/15 bg-white px-3 text-sm text-slate-800 outline-none transition-colors focus-visible:border-corporativo-azul focus-visible:ring-3 focus-visible:ring-corporativo-azul/15 disabled:cursor-not-allowed disabled:bg-slate-50 disabled:opacity-70"
          aria-label="Seleccionar medida de descongestión"
        >
          <option value="" disabled>
            {sinDespachoOrigen
              ? "No tiene un despacho origen asignado"
              : medidas.length === 0
                ? "No hay medidas habilitadas para su despacho"
                : "Seleccione una medida…"}
          </option>
          {medidas.map((medida) => (
            <option
              key={getSeleccionKey(medida.medidaId, medida.despachoOrigenId)}
              value={getSeleccionKey(medida.medidaId, medida.despachoOrigenId)}
            >
              {`Acuerdo ${medida.acuerdoNumero} de ${medida.acuerdoAnio} — ${medida.procesosAutorizados} proceso(s) autorizados`}
            </option>
          ))}
        </select>

        {medidaSeleccionada ? (
          <ProcesosMedidaResumen medida={medidaSeleccionada} />
        ) : sinDespachoOrigen ? (
          <MensajeEstado>
            Su usuario no tiene un despacho origen asignado en ninguna medida. Si su despacho
            participa como destino, la interfaz de destino estará disponible próximamente.
          </MensajeEstado>
        ) : sinMedidasHabilitadas ? (
          <MensajeEstado>
            Su despacho tiene medidas asignadas, pero ninguna está activa, notificada y vigente.
            Solicite al Consejo Seccional activar la medida o ampliar su fecha de fin.
          </MensajeEstado>
        ) : (
          <p className="text-sm text-slate-500">
            Seleccione una medida para consultar su resumen y registrar procesos.
          </p>
        )}
      </section>

      {medidaSeleccionada ? (
        <section className="space-y-4 rounded-2xl border border-corporativo-azul/10 bg-white p-5 shadow-sm">
          <SectionTitle numero="2" titulo="Gestione los procesos de la medida" />

          <ProcesosToolbar
            medida={medidaSeleccionada}
            busqueda={busqueda}
            onRegistrar={() => setDialogo({ tipo: "crear" })}
            onEnviar={abrirEnvio}
          />

          {procesos && procesos.items.length > 0 ? (
            <>
              <ProcesosTable
                procesos={procesos.items}
                onVer={(proceso) => setDialogo({ tipo: "detalle", procesoId: proceso.id })}
                onEditar={(proceso) => setDialogo({ tipo: "editar", proceso })}
                onEliminar={setProcesoEliminar}
              />
              <ProcesosPagination
                pagina={procesos.pagina}
                tamano={procesos.tamano}
                total={procesos.total}
                totalPaginas={procesos.totalPaginas}
                medidaId={medidaSeleccionada.medidaId}
                despachoOrigenId={medidaSeleccionada.despachoOrigenId}
                busqueda={busqueda}
              />
            </>
          ) : (
            <p className="rounded-xl border border-dashed border-corporativo-azul/25 bg-[#f8fbff] p-6 text-center text-sm text-slate-600">
              {busqueda
                ? "No se encontraron procesos con ese criterio de búsqueda."
                : "Aún no ha registrado procesos en esta medida. Use “Registrar proceso” para comenzar."}
            </p>
          )}
        </section>
      ) : null}

      {medidaSeleccionada && dialogo?.tipo === "crear" && (
        <ProcesoFormDialog
          medida={medidaSeleccionada}
          catalogos={catalogos}
          onCerrar={() => setDialogo(null)}
        />
      )}

      {medidaSeleccionada && dialogo?.tipo === "editar" && (
        <ProcesoFormDialog
          medida={medidaSeleccionada}
          catalogos={catalogos}
          proceso={dialogo.proceso}
          onCerrar={() => setDialogo(null)}
        />
      )}

      {medidaSeleccionada && dialogo?.tipo === "detalle" && (
        <ProcesoDetailDialog
          procesoId={dialogo.procesoId}
          medida={medidaSeleccionada}
          onEditar={(proceso) => setDialogo({ tipo: "editar", proceso })}
          onCerrar={() => setDialogo(null)}
        />
      )}

      {medidaSeleccionada && dialogo?.tipo === "envio" && (
        <EnvioProcesosDialog
          medida={medidaSeleccionada}
          pendientes={dialogo.pendientes}
          onCerrar={() => setDialogo(null)}
          onEnviado={() => setDialogo(null)}
        />
      )}

      <AlertDialog
        open={procesoEliminar !== null}
        onOpenChange={(abierto) => {
          if (!abierto && !isPending) {
            setProcesoEliminar(null);
          }
        }}
      >
        <AlertDialogContent>
          <AlertDialogHeader>
            <AlertDialogTitle>¿Eliminar el proceso?</AlertDialogTitle>
            <AlertDialogDescription>
              {procesoEliminar &&
                `Se eliminará el proceso ${procesoEliminar.codigo}. Esta acción no se puede deshacer.`}
            </AlertDialogDescription>
          </AlertDialogHeader>
          <AlertDialogFooter>
            <AlertDialogCancel disabled={isPending}>Cancelar</AlertDialogCancel>
            <AlertDialogAction
              disabled={isPending}
              onClick={(event) => {
                event.preventDefault();
                confirmarEliminacion();
              }}
              className="bg-red-600 text-white hover:bg-red-700 focus-visible:ring-red-300"
            >
              Sí, eliminar
            </AlertDialogAction>
          </AlertDialogFooter>
        </AlertDialogContent>
      </AlertDialog>
    </div>
  );
}

/** Título numerado de cada paso del flujo de procesos. */
function SectionTitle({ numero, titulo }: { numero: string; titulo: string }) {
  return (
    <div className="flex items-center gap-2.5 text-base font-semibold text-slate-800">
      <span className="flex h-7 w-7 shrink-0 items-center justify-center rounded-lg bg-corporativo-azul text-xs font-bold text-white">
        {numero}
      </span>
      <h2>{titulo}</h2>
    </div>
  );
}

/** Mensaje informativo cuando no hay medidas habilitadas o despacho origen. */
function MensajeEstado({ children }: { children: ReactNode }) {
  return (
    <p className="rounded-xl border border-corporativo-amarillo/60 bg-corporativo-amarillo/15 px-3 py-2 text-sm text-corporativo-azul">
      {children}
    </p>
  );
}
