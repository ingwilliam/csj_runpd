"use client";

import {
  useActionState,
  useEffect,
  useRef,
  useState,
  type ChangeEvent,
  type ComponentProps,
  type ReactNode,
} from "react";
import { cn } from "cn";
import { LoaderCircle, Plus, Save, Scale, Trash2, Upload } from "lucide-react";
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
import type { MedidaDetalle, OpcionesMedidas } from "@/lib/backend/types";
import {
  EXTENSIONES_ARCHIVO_MEDIDA,
  getArchivoValidationError,
  getDistribucionValidationError,
  getAdministradoresValidationError,
  getFechasValidationError,
  obtenerDespachosDistribucion,
} from "@/lib/medidas/medida-validation";
import { buildNombreCompleto } from "@/lib/usuarios/usuario-formato";
import { actualizarMedidaAction, crearMedidaAction, type MedidaActionState } from "./actions";
import { Field, FormSection, MensajeError } from "./medida-form-ui";

const ESTADO_INICIAL: MedidaActionState = { ok: false, message: null };
const ACCEPT_ARCHIVOS = EXTENSIONES_ARCHIVO_MEDIDA.join(",");
const ARCHIVO_VACIO: ArchivoSeleccionado = { nombre: null, error: null };

/** Fila de una distribución de procesos. La clave es estable para que React no mezcle filas al quitar otra. */
type FilaDistribucion = {
  clave: number;
  despachoOrigenId: string;
  despachoDestinoId: string;
  procesos: string;
};

/** Archivo elegido en un campo: su nombre si es válido, o el motivo por el que se rechazó. */
type ArchivoSeleccionado = {
  nombre: string | null;
  error: string | null;
};

type MedidaFormDialogProps = {
  opciones: OpcionesMedidas;
  /** Medida a editar. Si no se indica, el diálogo registra una medida nueva. */
  medida?: MedidaDetalle;
  onCerrar: () => void;
};

let ultimaClave = 0;

/** Genera una clave única para una fila nueva del formulario. */
function nuevaClave(): number {
  ultimaClave += 1;
  return ultimaClave;
}

/**
 * Diálogo para registrar o editar una medida de descongestión con su acuerdo, resolución opcional,
 * distribuciones de procesos y administradores por despacho. Al editar, todo llega precargado y
 * los archivos solo se reemplazan si se elige uno nuevo.
 * Se monta al abrirse y se desmonta al cerrarse, así las filas empiezan con los valores correctos cada vez.
 */
export function MedidaFormDialog({ opciones, medida, onCerrar }: MedidaFormDialogProps) {
  const esEdicion = medida !== undefined;
  const [estado, accion, isPending] = useActionState(
    esEdicion ? actualizarMedidaAction : crearMedidaAction,
    ESTADO_INICIAL,
  );
  const [fechaInicio, setFechaInicio] = useState(medida?.fechaInicio ?? "");
  const [fechaFin, setFechaFin] = useState(medida?.fechaFin ?? "");
  const [acuerdo, setAcuerdo] = useState<ArchivoSeleccionado>(ARCHIVO_VACIO);
  const [resolucion, setResolucion] = useState<ArchivoSeleccionado>(ARCHIVO_VACIO);
  const [distribuciones, setDistribuciones] = useState<FilaDistribucion[]>(() =>
    medida && medida.distribuciones.length > 0
      ? medida.distribuciones.map((distribucion) => ({
          clave: nuevaClave(),
          despachoOrigenId: distribucion.despachoOrigenId,
          despachoDestinoId: distribucion.despachoDestinoId,
          procesos: String(distribucion.procesosAutorizados),
        }))
      : [{ clave: nuevaClave(), despachoOrigenId: "", despachoDestinoId: "", procesos: "" }],
  );
  // Permite mostrar un despacho que ya no está en las opciones, para no perder los datos al editar.
  function buscarDespachoActual(id: string) {
    const distribucion = medida?.distribuciones.find(
      (fila) => fila.despachoOrigenId === id || fila.despachoDestinoId === id,
    );
    if (!distribucion) {
      return undefined;
    }

    const esOrigen = distribucion.despachoOrigenId === id;
    return {
      id,
      codigo: esOrigen ? distribucion.despachoOrigenCodigo : distribucion.despachoDestinoCodigo,
      nombre: esOrigen ? distribucion.despachoOrigenNombre : distribucion.despachoDestinoNombre,
    };
  }

  // Administrador elegido para cada despacho de la distribución (clave: id de despacho).
  const [usuariosPorDespacho, setUsuariosPorDespacho] = useState<Record<string, string>>(() =>
    medida
      ? Object.fromEntries(medida.administradores.map((administrador) => [
          administrador.despachoId,
          administrador.usuarioId,
        ]))
      : {},
  );

  // Notifica el resultado; al guardar correctamente se cierra el diálogo.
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

  // Los administradores se generan desde los despachos de la distribución, sin repetir despacho.
  const despachosDistribucion = obtenerDespachosDistribucion(distribuciones);
  // Los despachos vienen de las opciones; si uno ya no está disponible, se toma de la medida cargada.
  const despachosAdministrados = despachosDistribucion.flatMap((id) => {
    const opcion = opciones.despachos.find((despacho) => despacho.id === id);
    if (opcion) {
      return [opcion];
    }

    const actual = buscarDespachoActual(id);
    return actual ? [actual] : [];
  });
  const errorAdministradores = getAdministradoresValidationError(despachosDistribucion, usuariosPorDespacho);

  // Calcular las validaciones que bloquean el envío.
  const errorFechas = getFechasValidationError(fechaInicio, fechaFin);
  const hayErrorDistribucion = distribuciones.some(
    (fila) => getDistribucionValidationError(fila.despachoOrigenId, fila.despachoDestinoId) !== null,
  );
  const puedeRegistrar =
    !isPending
    && fechaInicio !== ""
    && fechaFin !== ""
    && errorFechas === null
    && !hayErrorDistribucion
    && (esEdicion || acuerdo.nombre !== null)
    && acuerdo.error === null
    && resolucion.error === null
    && errorAdministradores === null;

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
          <DialogTitle>{esEdicion ? "Editar medida" : "Materializar medida"}</DialogTitle>
          <DialogDescription>
            {esEdicion
              ? "Ajusta los datos del acuerdo, los traslados de procesos y los administradores. Los archivos solo cambian si eliges uno nuevo."
              : "Registra el acuerdo de descongestión, los traslados de procesos y los administradores de cada despacho."}
          </DialogDescription>
        </DialogHeader>

        <form action={accion} className="space-y-6">
          {medida && <input type="hidden" name="id" value={medida.id} />}

          <FormSection titulo="Acuerdo">
            <div className="grid gap-4 sm:grid-cols-2">
              <Field label="Número del acuerdo" htmlFor="medida-acuerdoNumero" required>
                <Input
                  id="medida-acuerdoNumero"
                  name="AcuerdoNumero"
                  defaultValue={medida?.acuerdoNumero}
                  maxLength={50}
                  required
                  disabled={isPending}
                  className="h-11 bg-white"
                />
              </Field>
              <Field label="Año del acuerdo" htmlFor="medida-acuerdoAnio" required>
                <Input
                  id="medida-acuerdoAnio"
                  name="AcuerdoAnio"
                  type="number"
                  defaultValue={medida?.acuerdoAnio}
                  min={1900}
                  max={2100}
                  required
                  disabled={isPending}
                  className="h-11 bg-white"
                />
              </Field>
              <Field label="Fecha de inicio" htmlFor="medida-fechaInicio" required>
                <Input
                  id="medida-fechaInicio"
                  name="FechaInicio"
                  type="date"
                  required
                  value={fechaInicio}
                  onChange={(evento) => setFechaInicio(evento.target.value)}
                  disabled={isPending}
                  className="h-11 bg-white"
                />
              </Field>
              <Field label="Fecha de fin" htmlFor="medida-fechaFin" required>
                <Input
                  id="medida-fechaFin"
                  name="FechaFin"
                  type="date"
                  required
                  min={fechaInicio || undefined}
                  value={fechaFin}
                  onChange={(evento) => setFechaFin(evento.target.value)}
                  disabled={isPending}
                  aria-invalid={errorFechas !== null}
                  className="h-11 bg-white"
                />
                {errorFechas && <MensajeError>{errorFechas}</MensajeError>}
              </Field>
            </div>
            <Field label="Descripción" htmlFor="medida-descripcion" hint="Objeto de la medida. Opcional.">
              <Input
                id="medida-descripcion"
                name="Descripcion"
                defaultValue={medida?.descripcion ?? ""}
                maxLength={300}
                disabled={isPending}
                className="h-11 bg-white"
              />
            </Field>
            <ArchivoField
              id="medida-acuerdoArchivo"
              name="AcuerdoArchivo"
              label="Archivo del acuerdo"
              hint={
                esEdicion
                  ? "Se conserva el archivo actual si no eliges otro. PDF, Word o Excel de máximo 15 MB."
                  : "Obligatorio. PDF, Word o Excel de máximo 15 MB."
              }
              required={!esEdicion}
              disabled={isPending}
              archivo={acuerdo}
              archivoActual={medida?.acuerdoArchivo ?? null}
              onChange={setAcuerdo}
            />
          </FormSection>

          <FormSection titulo="Resolución de creación de despachos (opcional)">
            <div className="grid gap-4 sm:grid-cols-2">
              <Field label="Número de la resolución" htmlFor="medida-resolucionNumero">
                <Input
                  id="medida-resolucionNumero"
                  name="ResolucionNumero"
                  defaultValue={medida?.resolucionNumero ?? ""}
                  maxLength={50}
                  disabled={isPending}
                  className="h-11 bg-white"
                />
              </Field>
              <Field label="Año de la resolución" htmlFor="medida-resolucionAnio">
                <Input
                  id="medida-resolucionAnio"
                  name="ResolucionAnio"
                  type="number"
                  defaultValue={medida?.resolucionAnio ?? ""}
                  min={1900}
                  max={2100}
                  disabled={isPending}
                  className="h-11 bg-white"
                />
              </Field>
            </div>
            <ArchivoField
              id="medida-resolucionArchivo"
              name="ResolucionArchivo"
              label="Archivo de la resolución"
              hint={
                esEdicion
                  ? "Se conserva el archivo actual si no eliges otro. PDF, Word o Excel de máximo 15 MB."
                  : "PDF, Word o Excel de máximo 15 MB."
              }
              disabled={isPending}
              archivo={resolucion}
              archivoActual={medida?.resolucionArchivo ?? null}
              onChange={setResolucion}
            />
          </FormSection>

          <FormSection titulo="Distribución de procesos">
            {distribuciones.map((fila, indice) => {
              const errorDistribucion = getDistribucionValidationError(
                fila.despachoOrigenId,
                fila.despachoDestinoId,
              );

              return (
                <div key={fila.clave} className="space-y-2">
                  <div className="grid gap-3 rounded-xl border border-slate-200 p-3 sm:grid-cols-[1fr_1fr_8rem_auto] sm:items-end">
                    <Field label="Despacho origen" htmlFor={`medida-distribucion-origen-${fila.clave}`} required>
                      <SelectField
                        id={`medida-distribucion-origen-${fila.clave}`}
                        name={`Distribuciones[${indice}].DespachoOrigenId`}
                        value={fila.despachoOrigenId}
                        onChange={(evento) => {
                          const nuevoOrigen = evento.target.value;
                          // Si el destino quedaría igual al nuevo origen, se limpia para obligar a elegirlo de nuevo.
                          setDistribuciones((filas) =>
                            filas.map((actual) =>
                              actual.clave === fila.clave
                                ? {
                                    ...actual,
                                    despachoOrigenId: nuevoOrigen,
                                    despachoDestinoId:
                                      actual.despachoDestinoId === nuevoOrigen ? "" : actual.despachoDestinoId,
                                  }
                                : actual,
                            ),
                          );
                        }}
                        required
                        disabled={isPending}
                      >
                        <OpcionesDespacho
                          despachos={opciones.despachos}
                          actual={buscarDespachoActual(fila.despachoOrigenId)}
                        />
                      </SelectField>
                    </Field>
                    <Field label="Despacho destino" htmlFor={`medida-distribucion-destino-${fila.clave}`} required>
                      <SelectField
                        id={`medida-distribucion-destino-${fila.clave}`}
                        name={`Distribuciones[${indice}].DespachoDestinoId`}
                        value={fila.despachoDestinoId}
                        onChange={(evento) =>
                          setDistribuciones((filas) =>
                            filas.map((actual) =>
                              actual.clave === fila.clave
                                ? { ...actual, despachoDestinoId: evento.target.value }
                                : actual,
                            ),
                          )
                        }
                        required
                        disabled={isPending}
                      >
                        <OpcionesDespacho
                          despachos={opciones.despachos}
                          excluirId={fila.despachoOrigenId}
                          actual={buscarDespachoActual(fila.despachoDestinoId)}
                        />
                      </SelectField>
                    </Field>
                    <Field label="Procesos" htmlFor={`medida-distribucion-procesos-${fila.clave}`} required>
                      <Input
                        id={`medida-distribucion-procesos-${fila.clave}`}
                        name={`Distribuciones[${indice}].ProcesosAutorizados`}
                        type="number"
                        min={1}
                        value={fila.procesos}
                        onChange={(evento) =>
                          setDistribuciones((filas) =>
                            filas.map((actual) =>
                              actual.clave === fila.clave
                                ? { ...actual, procesos: evento.target.value }
                                : actual,
                            ),
                          )
                        }
                        required
                        disabled={isPending}
                        className="h-11 bg-white"
                      />
                    </Field>
                    <QuitarFilaButton
                      disabled={isPending || distribuciones.length === 1}
                      onClick={() =>
                        setDistribuciones((filas) => filas.filter((actual) => actual.clave !== fila.clave))
                      }
                    />
                  </div>
                  {errorDistribucion && <MensajeError>{errorDistribucion}</MensajeError>}
                </div>
              );
            })}
            <AgregarFilaButton
              disabled={isPending}
              onClick={() =>
                setDistribuciones((filas) => [
                  ...filas,
                  { clave: nuevaClave(), despachoOrigenId: "", despachoDestinoId: "", procesos: "" },
                ])
              }
            >
              Agregar distribución
            </AgregarFilaButton>
          </FormSection>

          <FormSection titulo="Administradores por despacho">
            {despachosAdministrados.length === 0 && (
              <p className="text-sm text-slate-500">
                Selecciona los despachos de la distribución para asignar sus administradores.
              </p>
            )}
            {despachosAdministrados.map((despacho, indice) => {
              const usuarioElegido = usuariosPorDespacho[despacho.id] ?? "";
              const administradorActual = medida?.administradores.find(
                (administrador) => administrador.despachoId === despacho.id,
              );
              const usuarioActualFueraDeLista =
                usuarioElegido !== ""
                && !opciones.usuarios.some((usuario) => usuario.id === usuarioElegido);
              // Un administrador ya elegido en otro despacho no se ofrece de nuevo.
              const usuariosDisponibles = opciones.usuarios.filter(
                (usuario) =>
                  usuario.id === usuarioElegido
                  || !Object.values(usuariosPorDespacho).includes(usuario.id),
              );

              return (
                <div key={despacho.id} className="grid gap-3 rounded-xl border border-slate-200 p-3 sm:grid-cols-2 sm:items-end">
                  <Field label="Despacho" htmlFor={`medida-administrador-usuario-${indice}`}>
                    <p className="flex h-11 items-center rounded-lg border border-slate-200 bg-slate-50 px-3 text-sm text-slate-700">
                      {`${despacho.codigo} - ${despacho.nombre}`}
                    </p>
                    <input type="hidden" name={`Administradores[${indice}].DespachoId`} value={despacho.id} />
                  </Field>
                  <Field label="Administrador del despacho" htmlFor={`medida-administrador-usuario-${indice}`} required>
                    <SelectField
                      id={`medida-administrador-usuario-${indice}`}
                      name={`Administradores[${indice}].UsuarioId`}
                      value={usuarioElegido}
                      onChange={(evento) =>
                        setUsuariosPorDespacho((actuales) => ({
                          ...actuales,
                          [despacho.id]: evento.target.value,
                        }))
                      }
                      required
                      disabled={isPending}
                    >
                      <option value="" disabled>
                        {opciones.usuarios.length === 0
                          ? "No hay administradores de despacho en el consejo"
                          : usuariosDisponibles.length === 0
                            ? "No hay más administradores disponibles en el consejo"
                            : "Seleccione un usuario..."}
                      </option>
                      {usuarioActualFueraDeLista && administradorActual && (
                        <option value={usuarioElegido}>
                          {`${buildNombreCompleto(administradorActual)} (${administradorActual.correoElectronico})`}
                        </option>
                      )}
                      {usuariosDisponibles.map((usuario) => (
                        <option key={usuario.id} value={usuario.id}>
                          {`${buildNombreCompleto(usuario)} (${usuario.correoElectronico})`}
                        </option>
                      ))}
                    </SelectField>
                  </Field>
                </div>
              );
            })}
            {errorAdministradores && despachosAdministrados.length > 0 && (
              <MensajeError>{errorAdministradores}</MensajeError>
            )}
          </FormSection>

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
              disabled={!puedeRegistrar}
              className="h-11 bg-corporativo-azul px-6 text-white hover:bg-corporativo-azul/90"
            >
              {isPending ? <LoaderCircle className="animate-spin" /> : <Save />}
              {isPending ? "Guardando..." : esEdicion ? "Guardar cambios" : "Registrar medida"}
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  );
}

/** Opciones de despacho con un placeholder que obliga a elegir uno. Puede excluir un despacho ya elegido. */
function OpcionesDespacho({
  despachos,
  excluirId,
  actual,
}: {
  despachos: OpcionesMedidas["despachos"];
  excluirId?: string;
  actual?: { id: string; codigo: string; nombre: string };
}) {
  const disponibles = despachos.filter((despacho) => despacho.id !== excluirId);
  // Un despacho que ya no está en las opciones se muestra igual para no perder la selección guardada.
  const actualFueraDeLista = actual && !disponibles.some((despacho) => despacho.id === actual.id);

  return (
    <>
      <option value="" disabled>
        {disponibles.length === 0 ? "No hay despachos disponibles" : "Seleccione un despacho..."}
      </option>
      {actualFueraDeLista && (
        <option value={actual.id}>{`${actual.codigo} - ${actual.nombre}`}</option>
      )}
      {disponibles.map((despacho) => (
        <option key={despacho.id} value={despacho.id}>
          {`${despacho.codigo} - ${despacho.nombre}`}
        </option>
      ))}
    </>
  );
}

/**
 * Campo de archivo con un botón que abre el selector y el nombre del archivo elegido.
 * Valida extensión y tamaño al seleccionar; si el archivo no sirve, limpia el campo y muestra el motivo.
 */
function ArchivoField({
  id,
  name,
  label,
  hint,
  required = false,
  disabled,
  archivo,
  archivoActual,
  onChange,
}: {
  id: string;
  name: string;
  label: string;
  hint: string;
  required?: boolean;
  disabled: boolean;
  archivo: ArchivoSeleccionado;
  /** Nombre del archivo ya guardado, que se conserva si no se elige otro. */
  archivoActual?: string | null;
  onChange: (archivo: ArchivoSeleccionado) => void;
}) {
  const inputRef = useRef<HTMLInputElement>(null);

  function manejarSeleccion(evento: ChangeEvent<HTMLInputElement>) {
    const seleccionado = evento.target.files?.[0];
    if (!seleccionado) {
      onChange(ARCHIVO_VACIO);
      return;
    }

    const error = getArchivoValidationError(seleccionado);
    if (error) {
      // Se limpia el input para que el archivo rechazado no quede en el formulario.
      evento.target.value = "";
      onChange({ nombre: null, error });
      return;
    }

    onChange({ nombre: seleccionado.name, error: null });
  }

  return (
    <Field label={label} htmlFor={id} required={required} hint={hint}>
      <div className="flex items-center gap-3">
        <Button
          type="button"
          variant="outline"
          disabled={disabled}
          onClick={() => inputRef.current?.click()}
          className="h-11 shrink-0"
        >
          <Upload />
          Seleccionar archivo
        </Button>
        <span className="min-w-0 truncate text-sm text-slate-600">
          {archivo.nombre ?? archivoActual ?? "Ningún archivo seleccionado"}
        </span>
        <input
          ref={inputRef}
          id={id}
          name={name}
          type="file"
          accept={ACCEPT_ARCHIVOS}
          disabled={disabled}
          onChange={manejarSeleccion}
          className="sr-only"
          tabIndex={-1}
        />
      </div>
      {archivo.error && <MensajeError>{archivo.error}</MensajeError>}
    </Field>
  );
}

/** Botón para quitar una fila del formulario. */
function QuitarFilaButton({ disabled, onClick }: { disabled: boolean; onClick: () => void }) {
  return (
    <Button
      type="button"
      variant="outline"
      size="icon"
      disabled={disabled}
      onClick={onClick}
      aria-label="Quitar fila"
      className="h-11 w-11"
    >
      <Trash2 />
    </Button>
  );
}

/** Botón para agregar una fila al formulario. */
function AgregarFilaButton({
  disabled,
  onClick,
  children,
}: {
  disabled: boolean;
  onClick: () => void;
  children: ReactNode;
}) {
  return (
    <Button type="button" variant="outline" disabled={disabled} onClick={onClick} className="h-11">
      <Plus />
      {children}
    </Button>
  );
}

/** Selector nativo estilizado igual que en la administración de despachos. */
function SelectField({ className, children, ...props }: ComponentProps<"select">) {
  return (
    <select
      className={cn(
        "h-11 w-full rounded-lg border border-slate-200 bg-white px-3 text-sm text-slate-800 outline-none transition-colors focus-visible:border-ring focus-visible:ring-3 focus-visible:ring-ring/50 disabled:cursor-not-allowed disabled:opacity-60",
        className,
      )}
      {...props}
    >
      {children}
    </select>
  );
}
