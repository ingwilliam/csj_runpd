import type { ReactNode } from "react";
import { Building2, Landmark, ShieldCheck } from "lucide-react";
import { cn } from "cn";
import {
  ROLE_ADMINISTRADOR_DEL_CONSEJO_SECCIONAL,
  ROLE_ADMINISTRADOR_DEL_DESPACHO,
} from "@/lib/auth/modules";

/** Datos de identidad que se comparten en la bienvenida y las pantallas. */
export type IdentidadUsuario = {
  roles: string[];
  consejoSeccionalNombre: string | null;
  despachoNombre: string | null;
  /** Indica si los nombres de consejo y despacho se pudieron consultar. */
  contextoDisponible?: boolean;
};

type UserContextSummaryProps = {
  usuario: IdentidadUsuario;
  variant?: "light" | "dark";
  className?: string;
};

/**
 * Muestra los roles, el consejo seccional y el despacho en bloques consistentes.
 * @param usuario Identidad del usuario autenticado.
 * @param variant Variante visual para fondos claros u oscuros.
 * @param className Clases adicionales para ajustar el contenedor.
 * @returns Resumen de identidad listo para mostrar.
 */
export function UserContextSummary({
  usuario,
  variant = "light",
  className,
}: UserContextSummaryProps) {
  const esOscuro = variant === "dark";
  const requiereConsejo = usuario.roles.some(
    (rol) =>
      rol === ROLE_ADMINISTRADOR_DEL_CONSEJO_SECCIONAL
      || rol === ROLE_ADMINISTRADOR_DEL_DESPACHO,
  );
  const requiereDespacho = usuario.roles.includes(ROLE_ADMINISTRADOR_DEL_DESPACHO);
  const contextoNoDisponible = usuario.contextoDisponible === false;
  const mostrarConsejo = requiereConsejo || usuario.consejoSeccionalNombre !== null;
  const mostrarDespacho = requiereDespacho || usuario.despachoNombre !== null;
  const totalBloques = 1 + Number(mostrarConsejo) + Number(mostrarDespacho);
  const consejo = contextoNoDisponible
    ? "No disponible"
    : usuario.consejoSeccionalNombre ?? "Sin asignar";
  const despacho = contextoNoDisponible
    ? "No disponible"
    : usuario.despachoNombre ?? "Sin asignar";
  const consejoPendiente =
    requiereConsejo && !contextoNoDisponible && usuario.consejoSeccionalNombre === null;
  const despachoPendiente =
    requiereDespacho && !contextoNoDisponible && usuario.despachoNombre === null;

  return (
    <div
      className={cn(
        "grid w-full gap-3 rounded-2xl border p-3",
        totalBloques === 3 && "sm:grid-cols-2 lg:grid-cols-[minmax(0,1.25fr)_minmax(0,1fr)_minmax(0,1fr)]",
        totalBloques === 2 && "sm:grid-cols-2",
        esOscuro
          ? "border-white/10 bg-white/[0.07] backdrop-blur-sm"
          : "border-corporativo-azul/10 bg-white shadow-sm",
        className,
      )}
    >
      <ContextBlock
        icono={<ShieldCheck className="h-4 w-4" aria-hidden="true" />}
        etiqueta="Roles"
        esOscuro={esOscuro}
      >
        <ul className="flex flex-wrap gap-1.5" aria-label="Roles del usuario">
          {usuario.roles.length > 0 ? (
            usuario.roles.map((rol) => (
              <li
                key={rol}
                className={cn(
                  "rounded-full px-2.5 py-0.5 text-xs font-medium",
                  esOscuro
                    ? "bg-white/15 text-white ring-1 ring-white/10"
                    : "bg-corporativo-azul/10 text-corporativo-azul",
                )}
              >
                {rol}
              </li>
            ))
          ) : (
            <li className={cn("text-xs", esOscuro ? "text-white/65" : "text-slate-500")}>
              Sin roles asignados
            </li>
          )}
        </ul>
      </ContextBlock>

      {mostrarConsejo && (
        <ContextBlock
          icono={<Landmark className="h-4 w-4" aria-hidden="true" />}
          etiqueta="Consejo Seccional"
          esOscuro={esOscuro}
        >
          <span
            className={cn(
              "font-medium break-words",
              esOscuro
                ? consejoPendiente
                  ? "text-corporativo-amarillo"
                  : "text-white"
                : consejoPendiente
                  ? "text-amber-600"
                  : "text-slate-800",
            )}
          >
            {consejo}
          </span>
        </ContextBlock>
      )}

      {mostrarDespacho && (
        <ContextBlock
          icono={<Building2 className="h-4 w-4" aria-hidden="true" />}
          etiqueta="Despacho"
          esOscuro={esOscuro}
        >
          <span
            className={cn(
              "font-medium break-words",
              esOscuro
                ? despachoPendiente
                  ? "text-corporativo-amarillo"
                  : "text-white"
                : despachoPendiente
                  ? "text-amber-600"
                  : "text-slate-800",
            )}
          >
            {despacho}
          </span>
        </ContextBlock>
      )}
    </div>
  );
}

type ContextBlockProps = {
  icono: ReactNode;
  etiqueta: string;
  esOscuro: boolean;
  className?: string;
  children: ReactNode;
};

function ContextBlock({
  icono,
  etiqueta,
  esOscuro,
  className,
  children,
}: ContextBlockProps) {
  return (
    <div className={cn("flex min-w-0 items-start gap-2.5", className)}>
      <span
        className={cn(
          "mt-0.5 flex h-8 w-8 shrink-0 items-center justify-center rounded-xl",
          esOscuro
            ? "bg-white/10 text-corporativo-amarillo ring-1 ring-white/10"
            : "bg-corporativo-azul/10 text-corporativo-azul",
        )}
      >
        {icono}
      </span>
      <div className="min-w-0 space-y-1">
        <p
          className={cn(
            "text-[10px] font-semibold tracking-[0.14em] uppercase",
            esOscuro ? "text-white/55" : "text-slate-500",
          )}
        >
          {etiqueta}
        </p>
        <div className={cn("text-sm leading-5", esOscuro ? "text-white" : "text-slate-800")}>
          {children}
        </div>
      </div>
    </div>
  );
}
