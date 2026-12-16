import { cache } from "react";
import { redirect } from "next/navigation";
import { connection } from "next/server";
import { BackendError, getPerfilInBackend } from "@/lib/backend/client";
import { getSession } from "@/lib/auth/session-claims";
import { UserContextSummary, type IdentidadUsuario } from "./user-context-summary";

/**
 * Consulta la identidad del usuario una vez por petición y la comparte con la cabecera.
 * Si el token venció envía al login; ante un fallo no bloquea el resto del dashboard.
 * @returns Identidad del usuario autenticado.
 */
const obtenerIdentidadDashboard = cache(async (): Promise<IdentidadUsuario> => {
  await connection();

  const session = await getSession();
  if (!session) {
    redirect("/login");
  }

  try {
    return await getPerfilInBackend(session.token);
  } catch (error) {
    if (error instanceof BackendError && error.status === 401) {
      redirect("/login");
    }

    console.error("Error al consultar el perfil para la cabecera:", error);
    return {
      roles: session.roles,
      consejoSeccionalNombre: null,
      despachoNombre: null,
      contextoDisponible: false,
    };
  }
});

/** Contexto de sesión del mensaje de bienvenida: roles, consejo seccional y despacho. */
export async function DashboardContext() {
  const identidad = await obtenerIdentidadDashboard();
  return <UserContextSummary usuario={identidad} variant="light" />;
}

/** Marcador de carga del contexto de sesión en el mensaje de bienvenida. */
export function DashboardContextSkeleton() {
  return (
    <div
      role="status"
      aria-label="Cargando contexto de la sesión"
      className="grid gap-3 rounded-2xl border border-corporativo-azul/10 bg-white p-3 shadow-sm sm:grid-cols-2 lg:grid-cols-[minmax(0,1.25fr)_minmax(0,1fr)_minmax(0,1fr)]"
    >
      <span className="sr-only">Cargando contexto de la sesión…</span>
      {Array.from({ length: 3 }).map((_, index) => (
        <div
          key={index}
          aria-hidden="true"
          className="flex items-start gap-2.5"
        >
          <span className="h-8 w-8 shrink-0 animate-pulse rounded-xl bg-corporativo-azul/10" />
          <span className="space-y-1.5">
            <span className="block h-2.5 w-20 animate-pulse rounded bg-slate-200" />
            <span className="block h-4 w-32 animate-pulse rounded bg-slate-100" />
          </span>
        </div>
      ))}
    </div>
  );
}
