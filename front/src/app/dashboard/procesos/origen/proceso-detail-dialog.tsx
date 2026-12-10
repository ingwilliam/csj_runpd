"use client";

import { useEffect, useState, type ReactNode } from "react";
import { ExternalLink, Eye, LoaderCircle, Pencil } from "lucide-react";
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from "@/components/ui/dialog";
import { Button } from "@/components/ui/button";
import type { MedidaOrigen, Proceso } from "@/lib/backend/types";
import {
  formatFecha,
  formatFechaHoraUtc,
  getVigenciaInfo,
} from "@/lib/procesos/proceso-formato";
import { EstadoEnvioBadge, VigenciaBadge } from "../_components/procesos-badges";
import { obtenerProcesoAction, type ProcesoDetalleResult } from "./actions";
import { FormSection } from "./proceso-form-ui";

type ProcesoDetailDialogProps = {
  procesoId: string;
  medida: MedidaOrigen;
  onEditar: (proceso: Proceso) => void;
  onCerrar: () => void;
};

/** Muestra el detalle y las partes de un proceso de la medida. */
export function ProcesoDetailDialog({
  procesoId,
  medida,
  onEditar,
  onCerrar,
}: ProcesoDetailDialogProps) {
  const [resultado, setResultado] = useState<ProcesoDetalleResult | null>(null);

  useEffect(() => {
    let vigente = true;
    obtenerProcesoAction(procesoId).then((respuesta) => {
      if (vigente) {
        setResultado(respuesta);
      }
    });
    return () => {
      vigente = false;
    };
  }, [procesoId]);

  const vigencia = getVigenciaInfo(medida.fechaInicio, medida.fechaFin);

  return (
    <Dialog open onOpenChange={(nuevoEstado) => !nuevoEstado && onCerrar()}>
      <DialogContent className="max-h-[90vh] overflow-y-auto sm:max-w-3xl">
        <DialogHeader>
          <span className="mb-1 flex h-10 w-10 items-center justify-center rounded-xl bg-corporativo-amarillo/30 text-corporativo-azul">
            <Eye className="h-5 w-5" />
          </span>
          <DialogTitle>Detalle del proceso</DialogTitle>
          <DialogDescription>
            Consulta la información, las partes y el estado de envío del proceso.
          </DialogDescription>
        </DialogHeader>

        {resultado === null && (
          <p className="flex items-center gap-2 text-sm text-slate-500">
            <LoaderCircle className="h-4 w-4 animate-spin" />
            Cargando proceso…
          </p>
        )}

        {resultado?.ok === false && (
          <p role="alert" className="rounded-xl border border-red-200 bg-red-50 px-3 py-2 text-sm text-red-700">
            {resultado.message}
          </p>
        )}

        {resultado?.ok && (
          <div className="space-y-6">
            <FormSection titulo="Proceso">
              <dl className="grid gap-3 text-sm sm:grid-cols-2">
                <Dato etiqueta="Código" valor={<span className="font-mono">{resultado.proceso.codigo}</span>} />
                <Dato
                  etiqueta="Estado de envío"
                  valor={<EstadoEnvioBadge estado={resultado.proceso.estadoEnvio} />}
                />
                <Dato etiqueta="Estado procesal" valor={resultado.proceso.estadoProceso} />
                <Dato
                  etiqueta="Última actuación"
                  valor={formatFecha(resultado.proceso.fechaUltimaActuacion)}
                />
                <Dato
                  etiqueta="Despacho destino"
                  valor={`${resultado.proceso.despachoDestinoCodigo} - ${resultado.proceso.despachoDestinoNombre}`}
                />
                <Dato
                  etiqueta="Link del proceso"
                  valor={
                    resultado.proceso.linkProceso ? (
                      <a
                        href={resultado.proceso.linkProceso}
                        target="_blank"
                        rel="noopener noreferrer"
                        className="inline-flex items-center gap-1 text-corporativo-azul hover:underline"
                      >
                        Ver expediente
                        <ExternalLink aria-hidden="true" className="h-3.5 w-3.5" />
                      </a>
                    ) : (
                      "Sin link"
                    )
                  }
                />
                <Dato
                  etiqueta="Observaciones"
                  valor={resultado.proceso.observaciones ?? "Sin observaciones"}
                />
              </dl>
            </FormSection>

            <FormSection titulo="Medida de descongestión">
              <dl className="grid gap-3 text-sm sm:grid-cols-2">
                <Dato
                  etiqueta="Acuerdo"
                  valor={`${medida.acuerdoNumero} de ${medida.acuerdoAnio}`}
                />
                <Dato
                  etiqueta="Resolución"
                  valor={
                    medida.resolucionNumero
                      ? `${medida.resolucionNumero} de ${medida.resolucionAnio ?? ""}`
                      : "No aplica"
                  }
                />
                <Dato
                  etiqueta="Vigencia"
                  valor={
                    <span className="flex flex-wrap items-center gap-2">
                      {formatFecha(medida.fechaInicio)} al {formatFecha(medida.fechaFin)}
                      <VigenciaBadge info={vigencia} />
                    </span>
                  }
                />
                <Dato etiqueta="Consejo Seccional" valor={medida.consejoSeccionalNombre} />
              </dl>
            </FormSection>

            <FormSection titulo="Partes">
              <div className="grid gap-4 sm:grid-cols-2">
                <ListaPartes titulo="Demandantes" partes={resultado.proceso.demandantes} />
                <ListaPartes titulo="Demandados" partes={resultado.proceso.demandados} />
              </div>
            </FormSection>

            {resultado.proceso.estadoEnvio === "Enviado" && (
              <FormSection titulo="Envío">
                <dl className="grid gap-3 text-sm sm:grid-cols-2">
                  <Dato
                    etiqueta="Fecha de envío"
                    valor={
                      resultado.proceso.fechaEnvioUtc
                        ? formatFechaHoraUtc(resultado.proceso.fechaEnvioUtc)
                        : "Sin fecha"
                    }
                  />
                  <Dato etiqueta="Nota de envío" valor={resultado.proceso.notaEnvio ?? "Sin nota"} />
                </dl>
              </FormSection>
            )}
          </div>
        )}

        <DialogFooter>
          <Button type="button" variant="outline" onClick={onCerrar} className="h-11">
            Cerrar
          </Button>
          {resultado?.ok && resultado.proceso.estadoEnvio === "Pendiente" && (
            <Button
              type="button"
              onClick={() => onEditar(resultado.proceso)}
              className="h-11 bg-corporativo-azul px-6 text-white hover:bg-corporativo-azul/90"
            >
              <Pencil />
              Editar proceso
            </Button>
          )}
        </DialogFooter>
      </DialogContent>
    </Dialog>
  );
}

function Dato({ etiqueta, valor }: { etiqueta: string; valor: ReactNode }) {
  return (
    <div>
      <dt className="text-xs text-slate-500">{etiqueta}</dt>
      <dd className="break-words text-slate-800">{valor}</dd>
    </div>
  );
}

function ListaPartes({
  titulo,
  partes,
}: {
  titulo: string;
  partes: Proceso["demandantes"];
}) {
  return (
    <div>
      <p className="mb-1 text-xs font-semibold text-corporativo-azul">{titulo}</p>
      {partes.length === 0 ? (
        <p className="text-sm text-slate-500">Sin partes registradas.</p>
      ) : (
        <ul className="space-y-1 text-sm text-slate-700">
          {partes.map((parte) => (
            <li key={parte.id}>
              <span className="font-medium">{parte.nombreCompleto}</span>
              <span className="block text-xs text-slate-500">{parte.correoElectronico}</span>
            </li>
          ))}
        </ul>
      )}
    </div>
  );
}
