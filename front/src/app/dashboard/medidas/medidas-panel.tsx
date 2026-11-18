import { redirect } from "next/navigation";
import { connection } from "next/server";
import { RetryButton } from "@/components/retry-button";
import { BackendError, listMedidasInBackend, listOpcionesMedidasInBackend } from "@/lib/backend/client";
import type { MedidasPaginadas, OpcionesMedidas } from "@/lib/backend/types";
import {
  ROLE_ADMINISTRADOR_DEL_CONSEJO_SECCIONAL,
  ROLE_ADMINISTRADOR_DEL_SISTEMA,
} from "@/lib/auth/modules";
import { getSession } from "@/lib/auth/session-claims";
import { PageBreadcrumb } from "../page-breadcrumb";
import { MedidasManager } from "./medidas-manager";
import { parseFiltrosMedidas, TAMANO_PAGINA_MEDIDAS } from "./medidas-query";

type SearchParams = Promise<Record<string, string | string[] | undefined>>;

const ROLES_ACCESO = [
  ROLE_ADMINISTRADOR_DEL_CONSEJO_SECCIONAL,
  ROLE_ADMINISTRADOR_DEL_SISTEMA,
];

/**
 * Carga la gestión de medidas. Sin sesión envía al login; sin ninguno de los roles, de vuelta al panel.
 * Solo el Administrador del Consejo Seccional carga las opciones para registrar medidas.
 * Debe renderizarse dentro de un `<Suspense>` porque lee la cookie de sesión.
 */
export async function MedidasPanel({ searchParams }: { searchParams: SearchParams }) {
  // La sesión y los datos son por petición: se indica a Next que no se prerenderice este bloque.
  await connection();

  const filtros = parseFiltrosMedidas(await searchParams);
  const session = await getSession();
  if (!session) {
    redirect("/login");
  }
  if (!ROLES_ACCESO.some((rol) => session.roles.includes(rol))) {
    redirect("/dashboard");
  }

  const puedeGestionar = session.roles.includes(ROLE_ADMINISTRADOR_DEL_CONSEJO_SECCIONAL);

  // Paso 1: consultar el listado y, si aplica, las opciones de registro en paralelo.
  let medidas: MedidasPaginadas;
  let opciones: OpcionesMedidas | null;
  try {
    [medidas, opciones] = await Promise.all([
      listMedidasInBackend(session.token, {
        pagina: filtros.pagina,
        tamano: TAMANO_PAGINA_MEDIDAS,
        busqueda: filtros.busqueda,
        estado: filtros.estado,
      }),
      puedeGestionar ? listOpcionesMedidasInBackend(session.token) : Promise.resolve(null),
    ]);
  } catch (error) {
    // Un 401 significa que el token venció: se vuelve a pedir inicio de sesión.
    if (error instanceof BackendError && error.status === 401) {
      redirect("/login");
    }
    console.error("Error al consultar las medidas:", error);
    const message =
      error instanceof BackendError
        ? error.message
        : "No se pudieron cargar las medidas. Intenta más tarde.";
    return (
      <div className="space-y-6">
        <PageBreadcrumb items={[{ label: "Gestión de medidas de descongestión" }]} />
        <div role="alert" className="rounded-2xl border border-red-200 bg-red-50 p-6 text-red-700">
          <p>{message}</p>
          <div className="mt-4">
            <RetryButton className="bg-red-600 text-white hover:bg-red-700" />
          </div>
        </div>
      </div>
    );
  }

  // Paso 2: mostrar el listado con las acciones que corresponden al rol.
  return (
    <div className="space-y-6">
      <PageBreadcrumb items={[{ label: "Gestión de medidas de descongestión" }]} />
      <MedidasManager
        medidas={medidas}
        opciones={opciones}
        busqueda={filtros.busqueda}
        estado={filtros.estado}
      />
    </div>
  );
}
