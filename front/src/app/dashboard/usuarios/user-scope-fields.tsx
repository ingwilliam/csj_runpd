"use client";

import { useEffect, useState, type Dispatch, type SetStateAction } from "react";
import type { ConsejoSeccional, DespachoOpcion } from "@/lib/backend/types";
import { esIdentificadorValido } from "@/lib/usuarios/usuario-validation";
import { obtenerDespachosConsejoAction } from "./actions";
import { Field } from "./user-form-field";

type UserScopeFieldsProps = {
  /** Indica si el diálogo está abierto; sin abrirlo no se consultan despachos. */
  abierto: boolean;
  consejos: ConsejoSeccional[];
  consejoSeccionalId: string;
  despachoId: string;
  /** Usuario que se edita; permite conservar su despacho actual entre las opciones. */
  usuarioId?: string;
  /** Muestra el consejo cuando el usuario tiene un rol que lo exige. */
  necesitaConsejo: boolean;
  /** Muestra y exige el despacho cuando el usuario tiene el rol de Administrador del Despacho. */
  necesitaDespacho: boolean;
  disabled: boolean;
  onConsejoChange: Dispatch<SetStateAction<string>>;
  onDespachoChange: Dispatch<SetStateAction<string>>;
};

/**
 * Campos de consejo seccional y despacho compartidos por los formularios de usuario.
 * El despacho solo aparece con un consejo seleccionado y se recarga al cambiar de consejo.
 */
export function UserScopeFields({
  abierto,
  consejos,
  consejoSeccionalId,
  despachoId,
  usuarioId,
  necesitaConsejo,
  necesitaDespacho,
  disabled,
  onConsejoChange,
  onDespachoChange,
}: UserScopeFieldsProps) {
  const [despachos, setDespachos] = useState<DespachoOpcion[]>([]);
  const [consultado, setConsultado] = useState(false);
  const [errorDespachos, setErrorDespachos] = useState<string | null>(null);

  const consejoValido = esIdentificadorValido(consejoSeccionalId);
  const mostrarDespacho = necesitaDespacho && consejoValido;
  const cargandoDespachos = mostrarDespacho && !consultado && errorDespachos === null;

  useEffect(() => {
    // Sin rol de despacho o sin consejo válido no hay nada que consultar.
    if (!abierto || !necesitaDespacho || !consejoValido) {
      return;
    }

    let activo = true;

    void obtenerDespachosConsejoAction(consejoSeccionalId, usuarioId).then((resultado) => {
      if (!activo) {
        return;
      }

      setConsultado(true);
      if (!resultado.ok) {
        setDespachos([]);
        setErrorDespachos(resultado.message);
        return;
      }

      setDespachos(resultado.despachos);
      setErrorDespachos(null);

      // Si el despacho guardado ya no pertenece al consejo, se limpia para exigir uno válido.
      onDespachoChange((actual) =>
        actual && !resultado.despachos.some((despacho) => despacho.id === actual)
          ? ""
          : actual,
      );
    });

    return () => {
      activo = false;
    };
  }, [abierto, necesitaDespacho, consejoValido, consejoSeccionalId, usuarioId, onDespachoChange]);

  return (
    <>
      {necesitaConsejo && (
        <Field
          label="Consejo seccional"
          htmlFor="usuario-consejoSeccionalId"
          required
          hint="Obligatorio para los administradores del Consejo Seccional y del Despacho."
        >
          <select
            id="usuario-consejoSeccionalId"
            name="consejoSeccionalId"
            value={consejoSeccionalId}
            onChange={(event) => {
              setDespachos([]);
              setConsultado(false);
              setErrorDespachos(null);
              onConsejoChange(event.target.value);
              onDespachoChange("");
            }}
            required
            disabled={disabled}
            className="h-11 w-full rounded-md border border-slate-300 bg-white px-3 text-sm text-slate-800 focus-visible:ring-3 focus-visible:ring-ring/50 focus-visible:outline-none disabled:opacity-50"
          >
            <option value="" disabled>
              {consejos.length === 0
                ? "No hay consejos seccionales activos"
                : "Seleccione un consejo..."}
            </option>
            {consejos.map((consejo) => (
              <option key={consejo.id} value={consejo.id}>
                {consejo.nombre}
              </option>
            ))}
          </select>
        </Field>
      )}

      {mostrarDespacho && (
        <Field
          label="Despacho"
          htmlFor="usuario-despachoId"
          required
          hint="Obligatorio para el Administrador del Despacho. Solo se listan los despachos del consejo seleccionado."
        >
          <select
            id="usuario-despachoId"
            name="despachoId"
            value={despachoId}
            onChange={(event) => onDespachoChange(event.target.value)}
            required
            disabled={disabled || cargandoDespachos}
            className="h-11 w-full rounded-md border border-slate-300 bg-white px-3 text-sm text-slate-800 focus-visible:ring-3 focus-visible:ring-ring/50 focus-visible:outline-none disabled:opacity-50"
          >
            <option value="" disabled>
              {cargandoDespachos
                ? "Cargando despachos..."
                : errorDespachos
                  ? "No se pudieron cargar los despachos"
                  : despachos.length === 0
                    ? "No hay despachos disponibles en este consejo"
                    : "Seleccione un despacho..."}
            </option>
            {despachos.map((despacho) => (
              <option key={despacho.id} value={despacho.id}>
                {`${despacho.codigo} - ${despacho.nombre}`}
              </option>
            ))}
          </select>
          {errorDespachos && (
            <p role="alert" className="text-xs text-red-600">
              {errorDespachos}
            </p>
          )}
        </Field>
      )}
    </>
  );
}
