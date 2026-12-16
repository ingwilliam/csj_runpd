import { redirect } from "next/navigation";
import { connection } from "next/server";
import { RetryButton } from "@/components/retry-button";
import {
  BackendError,
  getPerfilInBackend,
  listCatalogosProcesosInBackend,
  listDespachosOrigenInBackend,
  listMedidasOrigenInBackend,
  listProcesosInBackend,
} from "@/lib/backend/client";
import type {
  CatalogosProcesos,
  DespachoProceso,
  MedidaOrigen,
  Perfil,
  ProcesosPaginados,
} from "@/lib/backend/types";
import { ROLE_ADMINISTRADOR_DEL_DESPACHO } from "@/lib/auth/modules";
import { getSession } from "@/lib/auth/session-claims";
import { PageBreadcrumb } from "../../page-breadcrumb";
import { ProcesosManager } from "./procesos-manager";
import { parseFiltrosProcesos, TAMANO_PAGINA_PROCESOS } from "./procesos-query";

type ProcesosPanelProps = {
  searchParams: Promise<Record<string, string | string[] | undefined>>;
};

/**
 * Carga la pantalla de procesos del despacho origen.
 * Sin sesión envía al login; sin el rol, de vuelta al panel.
 * Debe renderizarse dentro de un `<Suspense>` porque lee la cookie de sesión.
 */
export async function ProcesosPanel({ searchParams }: ProcesosPanelProps) {
  await connection();

  const filtros = parseFiltrosProcesos(await searchParams);
  const session = await getSession();
  if (!session) {
    redirect("/login");
  }
  if (!session.roles.includes(ROLE_ADMINISTRADOR_DEL_DESPACHO)) {
    redirect("/dashboard");
  }

  let despachos: DespachoProceso[];
  let medidas: MedidaOrigen[];
  let catalogos: CatalogosProcesos;
  let perfil: Perfil | null;

  // Paso 1: cargar los datos base de la pantalla en paralelo.
  try {
    [despachos, medidas, catalogos, perfil] = await Promise.all([
      listDespachosOrigenInBackend(session.token),
      listMedidasOrigenInBackend(session.token),
      listCatalogosProcesosInBackend(session.token),
      getPerfilInBackend(session.token).catch((error: unknown) => {
        if (error instanceof BackendError && error.status === 401) {
          redirect("/login");
        }
        console.error("Error al consultar el perfil para procesos:", error);
        return null;
      }),
    ]);
  } catch (error) {
    return renderError(error, "No se pudieron cargar los procesos. Intenta más tarde.");
  }

  // Paso 2: resolver la selección. Si solo hay una medida, se selecciona automáticamente.
  const seleccionada = medidas.find(
    (medida) =>
      medida.medidaId === filtros.medidaId
      && medida.despachoOrigenId === filtros.despachoOrigenId,
  );
  const medidaSeleccionada = seleccionada ?? (medidas.length === 1 ? medidas[0] : undefined);
  const seleccion = medidaSeleccionada
    ? {
        medidaId: medidaSeleccionada.medidaId,
        despachoOrigenId: medidaSeleccionada.despachoOrigenId,
      }
    : null;

  // Paso 3: cargar la página de procesos de la medida seleccionada.
  let procesos: ProcesosPaginados | null = null;
  if (seleccion) {
    try {
      procesos = await listProcesosInBackend(
        session.token,
        seleccion.medidaId,
        seleccion.despachoOrigenId,
        {
          pagina: filtros.pagina,
          tamano: TAMANO_PAGINA_PROCESOS,
          busqueda: filtros.busqueda,
        },
      );
    } catch (error) {
      return renderError(error, "No se pudieron cargar los procesos de la medida.");
    }
  }

  return (
    <div className="space-y-6">
      <PageBreadcrumb
        items={[
          { label: "Registro de procesos de descongestión", href: "/dashboard/procesos" },
          { label: "Despacho origen" },
        ]}
      />
      <ProcesosManager
        despachos={despachos}
        medidas={medidas}
        catalogos={catalogos}
        procesos={procesos}
        seleccion={seleccion}
        busqueda={filtros.busqueda}
        consejoSeccionalUsuarioNombre={perfil?.consejoSeccionalNombre ?? null}
      />
    </div>
  );
}

// Traduce un fallo de carga en el panel de error con opción de reintentar.
function renderError(error: unknown, fallback: string) {
  if (error instanceof BackendError && error.status === 401) {
    redirect("/login");
  }
  console.error("Error al consultar los procesos:", error);
  const message = error instanceof BackendError ? error.message : fallback;
  return (
    <div className="space-y-6">
      <PageBreadcrumb
        items={[
          { label: "Registro de procesos de descongestión", href: "/dashboard/procesos" },
          { label: "Despacho origen" },
        ]}
      />
      <div role="alert" className="rounded-2xl border border-red-200 bg-red-50 p-6 text-red-700">
        <p>{message}</p>
        <div className="mt-4">
          <RetryButton className="bg-red-600 text-white hover:bg-red-700" />
        </div>
      </div>
    </div>
  );
}
