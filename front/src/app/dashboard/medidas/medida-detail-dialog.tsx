"use client";

import { useEffect, useState, type ReactNode } from "react";
import { Download, LoaderCircle, Mail, Pencil, Scale } from "lucide-react";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import { Button } from "@/components/ui/button";
import type { MedidaDetalle } from "@/lib/backend/types";
import { buildNombreCompleto } from "@/lib/usuarios/usuario-formato";
import { obtenerMedidaAction, type MedidaDetalleActionResult } from "./actions";
import { FormSection } from "./medida-form-ui";
import { MedidaEstadoBadge, MedidaStatusBadge } from "./medida-badges";

type MedidaDetailDialogProps = {
  medidaId: string;
  /** Indica si el usuario puede editar la medida (Administrador del Consejo Seccional). */
  puedeEditar: boolean;
  onEditar: (medida: MedidaDetalle) => void;
  onNotificar: (medida: MedidaDetalle) => void;
  onCerrar: () => void;
};

/**
 * Muestra el detalle de una medida: acuerdo, resolución, traslados de procesos y administradores.
 * Los archivos aparecen solo por nombre, porque aún no hay descarga.
 */
export function MedidaDetailDialog({
  medidaId,
  puedeEditar,
  onEditar,
  onNotificar,
  onCerrar,
}: MedidaDetailDialogProps) {
  const [resultado, setResultado] = useState<MedidaDetalleActionResult | null>(null);

  useEffect(() => {
    let vigente = true;
    obtenerMedidaAction(medidaId).then((respuesta) => {
      if (vigente) {
        setResultado(respuesta);
      }
    });
    return () => {
      vigente = false;
    };
  }, [medidaId]);

  return (
    <Dialog open onOpenChange={(nuevoEstado) => !nuevoEstado && onCerrar()}>
      <DialogContent className="max-h-[90vh] overflow-y-auto sm:max-w-3xl">
        <DialogHeader>
          <span className="mb-1 flex h-10 w-10 items-center justify-center rounded-xl bg-corporativo-amarillo/30 text-corporativo-azul">
            <Scale className="h-5 w-5" />
          </span>
          <DialogTitle>Detalle de la medida</DialogTitle>
          <DialogDescription>
            Consulta el acuerdo, los traslados de procesos y los administradores actuales derivados del usuario de cada despacho.
          </DialogDescription>
        </DialogHeader>

        {resultado === null && (
          <p className="flex items-center gap-2 text-sm text-slate-500">
            <LoaderCircle className="h-4 w-4 animate-spin" />
            Cargando medida…
          </p>
        )}

        {resultado?.ok === false && (
          <p role="alert" className="rounded-xl border border-red-200 bg-red-50 px-3 py-2 text-sm text-red-700">
            {resultado.message}
          </p>
        )}

        {resultado?.ok && <DetalleMedida medida={resultado.medida} />}

        <DialogFooter>
          <Button type="button" variant="outline" onClick={onCerrar} className="h-11">
            Cerrar
          </Button>
          {puedeEditar && resultado?.ok && resultado.medida.activo && resultado.medida.estado === "Creada" && (
            <>
              <Button
                type="button"
                onClick={() => onNotificar(resultado.medida)}
                className="h-11 bg-corporativo-azul px-6 text-white hover:bg-corporativo-azul/90"
              >
                <Mail />
                Notificar medida
              </Button>
              <Button
                type="button"
                onClick={() => onEditar(resultado.medida)}
                className="h-11 ml-2 bg-corporativo-azul px-6 text-white hover:bg-corporativo-azul/90"
              >
                <Pencil />
                Editar medida
              </Button>
            </>
          )}
        </DialogFooter>
      </DialogContent>
    </Dialog>
  );
}

/** Contenido del detalle una vez cargada la medida. */
function DetalleMedida({ medida }: { medida: MedidaDetalle }) {
  return (
    <div className="space-y-6">
      <FormSection titulo="Acuerdo">
        <dl className="grid gap-3 text-sm sm:grid-cols-2">
          <Dato etiqueta="Número y año" valor={`${medida.acuerdoNumero} de ${medida.acuerdoAnio}`} />
          <Dato
            etiqueta="Estado"
            valor={
              <div className="flex items-center gap-2">
                <MedidaEstadoBadge estado={medida.estado} />
                <MedidaStatusBadge activo={medida.activo} />
              </div>
            }
          />
          <Dato etiqueta="Vigencia" valor={`${formatFecha(medida.fechaInicio)} – ${formatFecha(medida.fechaFin)}`} />
          <Dato etiqueta="Consejo seccional" valor={medida.consejoSeccionalNombre} />
          <Dato etiqueta="Descripción" valor={medida.descripcion ?? "Sin descripción"} />
          <DescargaDato
            etiqueta="Archivo del acuerdo"
            medidaId={medida.id}
            tipo="acuerdo"
            archivo={medida.acuerdoArchivo}
          />
        </dl>
      </FormSection>

      <FormSection titulo="Resolución de creación de despachos">
        {medida.resolucionNumero ? (
          <dl className="grid gap-3 text-sm sm:grid-cols-2">
            <Dato etiqueta="Número y año" valor={`${medida.resolucionNumero} de ${medida.resolucionAnio ?? ""}`} />
            <DescargaDato
              etiqueta="Archivo"
              medidaId={medida.id}
              tipo="resolucion"
              archivo={medida.resolucionArchivo}
            />
          </dl>
        ) : (
          <p className="text-sm text-slate-500">La medida no tiene resolución registrada.</p>
        )}
      </FormSection>

      <FormSection titulo="Distribución de procesos">
        <ul className="divide-y divide-slate-100 rounded-xl border border-slate-200">
          {medida.distribuciones.map((distribucion, indice) => (
            <li key={indice} className="grid gap-1 p-3 text-sm sm:grid-cols-[1fr_1fr_auto]">
              <span className="text-slate-700">
                <span className="text-xs text-slate-500">Origen</span>
                <br />
                {distribucion.despachoOrigenCodigo} - {distribucion.despachoOrigenNombre}
              </span>
              <span className="text-slate-700">
                <span className="text-xs text-slate-500">Destino</span>
                <br />
                {distribucion.despachoDestinoCodigo} - {distribucion.despachoDestinoNombre}
              </span>
              <span className="font-medium text-corporativo-azul sm:text-right">
                {distribucion.procesosAutorizados} procesos
              </span>
            </li>
          ))}
        </ul>
      </FormSection>

      <FormSection titulo="Administradores actuales por despacho">
        <p className="text-xs text-slate-500">
          El administrador se toma del usuario asignado a cada despacho. Esta información es de solo lectura.
        </p>
        {medida.administradores.length === 0 ? (
          <p className="rounded-xl border border-dashed border-slate-200 bg-slate-50 px-3 py-2 text-sm text-slate-500">
            No hay administradores asignados a los despachos de esta medida.
          </p>
        ) : (
          <ul className="divide-y divide-slate-100 rounded-xl border border-slate-200">
            {medida.administradores.map((administrador) => (
              <li key={administrador.despachoCodigo} className="grid gap-1 p-3 text-sm sm:grid-cols-2">
                <span className="text-slate-700">
                  {administrador.despachoCodigo} - {administrador.despachoNombre}
                </span>
                <span className="text-slate-700">
                  {buildNombreCompleto(administrador)} ({administrador.correoElectronico})
                  {!administrador.activo && (
                    <span className="ml-1 font-medium text-amber-700">- Inactivo</span>
                  )}
                </span>
              </li>
            ))}
          </ul>
        )}
      </FormSection>
    </div>
  );
}

/** Par etiqueta y valor del detalle. */
function Dato({ etiqueta, valor }: { etiqueta: string; valor: ReactNode }) {
  return (
    <div>
      <dt className="text-xs text-slate-500">{etiqueta}</dt>
      <dd className="break-words text-slate-800">{valor}</dd>
    </div>
  );
}

/** Dato con el nombre del archivo y un botón para descargarlo. */
function DescargaDato({
  etiqueta,
  medidaId,
  tipo,
  archivo,
}: {
  etiqueta: string;
  medidaId: string;
  tipo: "acuerdo" | "resolucion";
  archivo: string | null;
}) {
  return (
    <div>
      <dt className="text-xs text-slate-500">{etiqueta}</dt>
      {archivo ? (
        <dd className="flex flex-wrap items-center gap-2">
          <span className="break-all text-slate-800">{archivo}</span>
          <Button asChild variant="outline" size="sm">
            <a href={`/api/medidas/${medidaId}/archivos/${tipo}`} download>
              <Download />
              Descargar
            </a>
          </Button>
        </dd>
      ) : (
        <dd className="text-slate-800">Sin archivo</dd>
      )}
    </div>
  );
}

/** Formatea AAAA-MM-DD como DD/MM/AAAA. */
function formatFecha(fecha: string): string {
  const [anio, mes, dia] = fecha.split("-");
  return `${dia}/${mes}/${anio}`;
}
