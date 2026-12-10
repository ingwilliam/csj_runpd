"use client";

import { useActionState, useEffect, useState } from "react";
import { LoaderCircle, Plus, Save, Scale, Trash2 } from "lucide-react";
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
  CatalogosProcesos,
  MedidaOrigen,
  ParteProceso,
  Proceso,
  TipoPersonaProceso,
} from "@/lib/backend/types";
import { getHoyColombia, getTipoPersonaLabel } from "@/lib/procesos/proceso-formato";
import {
  getCodigoValidationError,
  getDistribucionValidationError,
  getFechaActuacionValidationError,
  getLinkValidationError,
  getObservacionesValidationError,
  getPartesValidationError,
  type ParteValidable,
} from "@/lib/procesos/proceso-validation";
import {
  actualizarProcesoAction,
  crearProcesoAction,
  type ProcesoActionState,
} from "./actions";
import { Field, FormSection, MensajeError, SelectField } from "./proceso-form-ui";

const ESTADO_INICIAL: ProcesoActionState = { ok: false, message: null };

type ParteForm = {
  clave: number;
  tipoPersona: TipoPersonaProceso;
  primerNombre: string;
  segundoNombre: string;
  primerApellido: string;
  segundoApellido: string;
  razonSocial: string;
  correoElectronico: string;
};

type ProcesoFormDialogProps = {
  medida: MedidaOrigen;
  catalogos: CatalogosProcesos;
  proceso?: Proceso;
  onCerrar: () => void;
};

let ultimaClave = 0;

function nuevaClave(): number {
  ultimaClave += 1;
  return ultimaClave;
}

function parteVacia(): ParteForm {
  return {
    clave: nuevaClave(),
    tipoPersona: "Natural",
    primerNombre: "",
    segundoNombre: "",
    primerApellido: "",
    segundoApellido: "",
    razonSocial: "",
    correoElectronico: "",
  };
}

function parteDesde(parte: ParteProceso): ParteForm {
  return {
    clave: nuevaClave(),
    tipoPersona: parte.tipoPersona,
    primerNombre: parte.primerNombre ?? "",
    segundoNombre: parte.segundoNombre ?? "",
    primerApellido: parte.primerApellido ?? "",
    segundoApellido: parte.segundoApellido ?? "",
    razonSocial: parte.razonSocial ?? "",
    correoElectronico: parte.correoElectronico,
  };
}

/**
 * Diálogo para registrar o editar un proceso pendiente de envío.
 * Al editar no se permite cambiar la distribución: el backend conserva la ruta original.
 */
export function ProcesoFormDialog({
  medida,
  catalogos,
  proceso,
  onCerrar,
}: ProcesoFormDialogProps) {
  const esEdicion = proceso !== undefined;
  const [estado, accion, isPending] = useActionState(
    esEdicion ? actualizarProcesoAction : crearProcesoAction,
    ESTADO_INICIAL,
  );
  const [codigo, setCodigo] = useState(proceso?.codigo ?? "");
  const [estadoProceso, setEstadoProceso] = useState(proceso?.estadoProceso ?? "");
  const [fechaUltimaActuacion, setFechaUltimaActuacion] = useState(
    proceso?.fechaUltimaActuacion ?? "",
  );
  const [linkProceso, setLinkProceso] = useState(proceso?.linkProceso ?? "");
  const [observaciones, setObservaciones] = useState(proceso?.observaciones ?? "");
  const [distribucionId, setDistribucionId] = useState(
    proceso?.distribucionId
      ?? (medida.destinos.length === 1 ? medida.destinos[0].distribucionId : ""),
  );
  const [demandantes, setDemandantes] = useState<ParteForm[]>(() =>
    proceso && proceso.demandantes.length > 0
      ? proceso.demandantes.map(parteDesde)
      : [parteVacia()],
  );
  const [demandados, setDemandados] = useState<ParteForm[]>(() =>
    proceso && proceso.demandados.length > 0
      ? proceso.demandados.map(parteDesde)
      : [parteVacia()],
  );
  const [hoy] = useState(() => getHoyColombia());

  const destinoSeleccionado = medida.destinos.find(
    (destino) => destino.distribucionId === distribucionId,
  );

  const errorCodigo = codigo ? getCodigoValidationError(codigo) : null;
  const errorFecha = fechaUltimaActuacion
    ? getFechaActuacionValidationError(fechaUltimaActuacion)
    : null;
  const errorLink = getLinkValidationError(linkProceso);
  const errorObservaciones = getObservacionesValidationError(observaciones);
  const errorDistribucion = getDistribucionValidationError(
    distribucionId,
    medida.destinos.length,
  );
  const errorPartes = getPartesValidationError(
    aPartesValidables(demandantes),
    aPartesValidables(demandados),
  );
  const hayDatosPartes = [...demandantes, ...demandados].some((parte) =>
    [
      parte.primerNombre,
      parte.segundoNombre,
      parte.primerApellido,
      parte.segundoApellido,
      parte.razonSocial,
      parte.correoElectronico,
    ].some((valor) => valor.trim() !== ""),
  );
  const puedeGuardar =
    !isPending
    && codigo.length === 23
    && estadoProceso !== ""
    && fechaUltimaActuacion !== ""
    && distribucionId !== ""
    && errorCodigo === null
    && errorFecha === null
    && errorLink === null
    && errorObservaciones === null
    && errorPartes === null;

  useEffect(() => {
    if (!estado.message) {
      return;
    }
    if (estado.ok) {
      toast.success(estado.message);
      onCerrar();
      return;
    }
    toast.error(estado.message);
  }, [estado, onCerrar]);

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
          <span className="mb-1 flex h-10 w-10 items-center justify-center rounded-xl bg-corporativo-amarillo/30 text-corporativo-azul">
            <Scale className="h-5 w-5" />
          </span>
          <DialogTitle>{esEdicion ? "Editar proceso" : "Registrar proceso"}</DialogTitle>
          <DialogDescription>
            {esEdicion
              ? `Edita los datos y las partes del proceso ${proceso.codigo}.`
              : `Registra un proceso dentro de la medida. ${
                  medida.procesosRegistrados + 1
                } de ${medida.procesosAutorizados} autorizados.`}
          </DialogDescription>
        </DialogHeader>

        <form action={accion} className="space-y-6">
          {proceso && <input type="hidden" name="id" value={proceso.id} />}
          <input type="hidden" name="medidaId" value={medida.medidaId} />
          <input type="hidden" name="despachoOrigenId" value={medida.despachoOrigenId} />

          <FormSection titulo="Datos del proceso">
            <div className="grid gap-4 sm:grid-cols-2">
              <Field label="Código del proceso" htmlFor="proceso-codigo" required hint="23 dígitos del número de radicación.">
                <Input
                  id="proceso-codigo"
                  name="Codigo"
                  value={codigo}
                  onChange={(evento) =>
                    setCodigo(evento.target.value.replace(/\D/g, "").slice(0, 23))
                  }
                  inputMode="numeric"
                  maxLength={23}
                  placeholder="Ej: 05001400300320240012300"
                  disabled={isPending}
                  aria-invalid={errorCodigo !== null}
                  className="h-11 bg-white font-mono"
                />
                <p className="text-right text-xs text-slate-500">{codigo.length}/23</p>
                {errorCodigo && <MensajeError>{errorCodigo}</MensajeError>}
              </Field>

              <Field label="Estado del proceso" htmlFor="proceso-estado" required>
                <SelectField
                  id="proceso-estado"
                  name="EstadoProceso"
                  value={estadoProceso}
                  onChange={(evento) => setEstadoProceso(evento.target.value)}
                  disabled={isPending}
                  required
                >
                  <option value="" disabled>
                    Seleccione una opción…
                  </option>
                  {catalogos.estadosProceso.map((opcion) => (
                    <option key={opcion} value={opcion}>
                      {opcion}
                    </option>
                  ))}
                </SelectField>
              </Field>

              <Field label="Fecha de última actuación" htmlFor="proceso-fecha" required>
                <Input
                  id="proceso-fecha"
                  name="FechaUltimaActuacion"
                  type="date"
                  value={fechaUltimaActuacion}
                  onChange={(evento) => setFechaUltimaActuacion(evento.target.value)}
                  max={hoy}
                  disabled={isPending}
                  aria-invalid={errorFecha !== null}
                  className="h-11 bg-white"
                />
                {errorFecha && <MensajeError>{errorFecha}</MensajeError>}
              </Field>

              <Field label="Link del proceso" htmlFor="proceso-link" hint="Opcional. Debe iniciar por http:// o https://.">
                <Input
                  id="proceso-link"
                  name="LinkProceso"
                  type="url"
                  value={linkProceso}
                  onChange={(evento) => setLinkProceso(evento.target.value)}
                  maxLength={500}
                  placeholder="https://..."
                  disabled={isPending}
                  aria-invalid={errorLink !== null}
                  className="h-11 bg-white"
                />
                {errorLink && <MensajeError>{errorLink}</MensajeError>}
              </Field>
            </div>

            <Field label="Observaciones" htmlFor="proceso-observaciones" hint="Opcional. Máximo 1.000 caracteres.">
              <textarea
                id="proceso-observaciones"
                name="Observaciones"
                value={observaciones}
                onChange={(evento) => setObservaciones(evento.target.value)}
                maxLength={1000}
                rows={3}
                disabled={isPending}
                className="w-full resize-y rounded-lg border border-input bg-white px-3 py-2 text-sm text-slate-800 outline-none transition-colors focus-visible:border-ring focus-visible:ring-3 focus-visible:ring-ring/50 disabled:bg-slate-50 disabled:opacity-70"
              />
              {errorObservaciones && <MensajeError>{errorObservaciones}</MensajeError>}
            </Field>
          </FormSection>

          <FormSection titulo="Despacho destino">
            {medida.destinos.length === 0 ? (
              <MensajeError>La medida no tiene distribuciones autorizadas.</MensajeError>
            ) : esEdicion ? (
              <>
                <input type="hidden" name="DistribucionId" value={distribucionId} />
                <p className="rounded-lg border border-slate-200 bg-slate-50 px-3 py-2 text-sm text-slate-700">
                  {proceso?.despachoDestinoCodigo} - {proceso?.despachoDestinoNombre}
                </p>
                <p className="text-xs text-slate-500">
                  El destino no se puede cambiar en la edición. Si necesita otro destino, elimine el
                  proceso y regístrelo de nuevo.
                </p>
              </>
            ) : medida.destinos.length === 1 ? (
              <>
                <input
                  type="hidden"
                  name="DistribucionId"
                  value={medida.destinos[0].distribucionId}
                />
                <p className="rounded-lg border border-slate-200 bg-slate-50 px-3 py-2 text-sm text-slate-700">
                  {medida.destinos[0].codigo} - {medida.destinos[0].nombre}
                </p>
              </>
            ) : (
              <Field label="Despacho destino" htmlFor="proceso-destino" required>
                <SelectField
                  id="proceso-destino"
                  name="DistribucionId"
                  value={distribucionId}
                  onChange={(evento) => setDistribucionId(evento.target.value)}
                  disabled={isPending}
                  required
                >
                  <option value="" disabled>
                    Seleccione el destino…
                  </option>
                  {medida.destinos.map((destino) => (
                    <option key={destino.distribucionId} value={destino.distribucionId}>
                      {destino.codigo} - {destino.nombre} ({destino.procesosRegistrados}/{destino.procesosAutorizados})
                    </option>
                  ))}
                </SelectField>
              </Field>
            )}

            {destinoSeleccionado && (
              <p className="text-xs text-slate-500">
                Cupo del destino: {destinoSeleccionado.procesosRegistrados} de{" "}
                {destinoSeleccionado.procesosAutorizados} procesos registrados.
              </p>
            )}
            {errorDistribucion && <MensajeError>{errorDistribucion}</MensajeError>}
          </FormSection>

          <FormSection titulo="Demandantes">
            <ListaPartes
              rol="Demandantes"
              etiqueta="Demandante"
              partes={demandantes}
              catalogos={catalogos}
              disabled={isPending}
              onCambiar={setDemandantes}
              onAgregar={() => setDemandantes((partes) => [...partes, parteVacia()])}
              onQuitar={(indice) =>
                setDemandantes((partes) => partes.filter((_, posicion) => posicion !== indice))
              }
            />
          </FormSection>

          <FormSection titulo="Demandados">
            <ListaPartes
              rol="Demandados"
              etiqueta="Demandado"
              partes={demandados}
              catalogos={catalogos}
              disabled={isPending}
              onCambiar={setDemandados}
              onAgregar={() => setDemandados((partes) => [...partes, parteVacia()])}
              onQuitar={(indice) =>
                setDemandados((partes) => partes.filter((_, posicion) => posicion !== indice))
              }
            />
          </FormSection>

          {errorPartes && hayDatosPartes && <MensajeError>{errorPartes}</MensajeError>}
          {estado.message && !estado.ok && (
            <p
              role="alert"
              className="rounded-xl border border-red-200 bg-red-50 px-3 py-2 text-sm text-red-700"
            >
              {estado.message}
            </p>
          )}

          <DialogFooter>
            <DialogClose asChild>
              <Button type="button" variant="outline" disabled={isPending} className="h-11">
                Cancelar
              </Button>
            </DialogClose>
            <Button
              type="submit"
              disabled={!puedeGuardar}
              className="h-11 bg-corporativo-azul px-6 text-white hover:bg-corporativo-azul/90"
            >
              {isPending ? <LoaderCircle className="animate-spin" /> : <Save />}
              {isPending ? "Guardando…" : esEdicion ? "Guardar cambios" : "Registrar proceso"}
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  );
}

function ListaPartes({
  rol,
  etiqueta,
  partes,
  catalogos,
  disabled,
  onCambiar,
  onAgregar,
  onQuitar,
}: {
  rol: "Demandantes" | "Demandados";
  etiqueta: string;
  partes: ParteForm[];
  catalogos: CatalogosProcesos;
  disabled: boolean;
  onCambiar: (partes: ParteForm[]) => void;
  onAgregar: () => void;
  onQuitar: (indice: number) => void;
}) {
  function actualizar(indice: number, cambios: Partial<ParteForm>) {
    onCambiar(partes.map((parte, posicion) =>
      posicion === indice ? { ...parte, ...cambios } : parte,
    ));
  }

  return (
    <div className="space-y-3">
      {partes.map((parte, indice) => (
        <div
          key={parte.clave}
          className="space-y-3 rounded-xl border border-slate-200 bg-slate-50/60 p-3"
        >
          <div className="flex items-center justify-between gap-2">
            <p className="text-sm font-medium text-slate-700">
              {etiqueta} {indice + 1}
            </p>
            <Button
              type="button"
              variant="ghost"
              size="icon-sm"
              disabled={disabled || partes.length === 1}
              onClick={() => onQuitar(indice)}
              title="Quitar parte"
              aria-label={`Quitar ${etiqueta} ${indice + 1}`}
              className="text-red-600 hover:bg-red-50 hover:text-red-700"
            >
              <Trash2 />
            </Button>
          </div>

          <div className="grid gap-3 sm:grid-cols-2">
            <Field label="Tipo de persona" htmlFor={`${rol}-${parte.clave}-tipo`} required>
              <SelectField
                id={`${rol}-${parte.clave}-tipo`}
                name={`${rol}[${indice}].TipoPersona`}
                value={parte.tipoPersona}
                onChange={(evento) =>
                  actualizar(indice, {
                    tipoPersona: evento.target.value as TipoPersonaProceso,
                  })
                }
                disabled={disabled}
              >
                {catalogos.tiposPersona.map((tipo) => (
                  <option key={tipo} value={tipo}>
                    {getTipoPersonaLabel(tipo)}
                  </option>
                ))}
              </SelectField>
            </Field>

            {parte.tipoPersona === "Natural" ? (
              <>
                <Field label="Primer nombre" htmlFor={`${rol}-${parte.clave}-primer-nombre`} required>
                  <Input
                    id={`${rol}-${parte.clave}-primer-nombre`}
                    name={`${rol}[${indice}].PrimerNombre`}
                    value={parte.primerNombre}
                    onChange={(evento) => actualizar(indice, { primerNombre: evento.target.value })}
                    maxLength={80}
                    disabled={disabled}
                    className="h-11 bg-white"
                  />
                </Field>
                <Field label="Segundo nombre" htmlFor={`${rol}-${parte.clave}-segundo-nombre`}>
                  <Input
                    id={`${rol}-${parte.clave}-segundo-nombre`}
                    name={`${rol}[${indice}].SegundoNombre`}
                    value={parte.segundoNombre}
                    onChange={(evento) => actualizar(indice, { segundoNombre: evento.target.value })}
                    maxLength={80}
                    disabled={disabled}
                    className="h-11 bg-white"
                  />
                </Field>
                <Field label="Primer apellido" htmlFor={`${rol}-${parte.clave}-primer-apellido`} required>
                  <Input
                    id={`${rol}-${parte.clave}-primer-apellido`}
                    name={`${rol}[${indice}].PrimerApellido`}
                    value={parte.primerApellido}
                    onChange={(evento) => actualizar(indice, { primerApellido: evento.target.value })}
                    maxLength={80}
                    disabled={disabled}
                    className="h-11 bg-white"
                  />
                </Field>
                <Field label="Segundo apellido" htmlFor={`${rol}-${parte.clave}-segundo-apellido`}>
                  <Input
                    id={`${rol}-${parte.clave}-segundo-apellido`}
                    name={`${rol}[${indice}].SegundoApellido`}
                    value={parte.segundoApellido}
                    onChange={(evento) => actualizar(indice, { segundoApellido: evento.target.value })}
                    maxLength={80}
                    disabled={disabled}
                    className="h-11 bg-white"
                  />
                </Field>
              </>
            ) : (
              <Field
                label="Razón social"
                htmlFor={`${rol}-${parte.clave}-razon`}
                required
                className="sm:col-span-2"
              >
                <Input
                  id={`${rol}-${parte.clave}-razon`}
                  name={`${rol}[${indice}].RazonSocial`}
                  value={parte.razonSocial}
                  onChange={(evento) => actualizar(indice, { razonSocial: evento.target.value })}
                  maxLength={200}
                  disabled={disabled}
                  className="h-11 bg-white"
                />
              </Field>
            )}

            <Field
              label="Correo electrónico"
              htmlFor={`${rol}-${parte.clave}-correo`}
              required
              className="sm:col-span-2"
            >
              <Input
                id={`${rol}-${parte.clave}-correo`}
                name={`${rol}[${indice}].CorreoElectronico`}
                type="email"
                value={parte.correoElectronico}
                onChange={(evento) => actualizar(indice, { correoElectronico: evento.target.value })}
                maxLength={254}
                disabled={disabled}
                className="h-11 bg-white"
              />
            </Field>
          </div>
        </div>
      ))}

      <Button
        type="button"
        variant="outline"
        onClick={onAgregar}
        disabled={disabled}
        className="h-10"
      >
        <Plus />
        Agregar {etiqueta.toLowerCase()}
      </Button>
    </div>
  );
}

function aPartesValidables(partes: ParteForm[]): ParteValidable[] {
  return partes.map((parte) => ({
    tipoPersona: parte.tipoPersona,
    primerNombre: parte.primerNombre,
    segundoNombre: parte.segundoNombre,
    primerApellido: parte.primerApellido,
    segundoApellido: parte.segundoApellido,
    razonSocial: parte.razonSocial,
    correoElectronico: parte.correoElectronico,
  }));
}
