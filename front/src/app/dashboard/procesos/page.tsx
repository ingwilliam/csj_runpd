import { Suspense } from "react";
import type { Metadata } from "next";
import Link from "next/link";
import { redirect } from "next/navigation";
import { ArrowRight, ClipboardList, Inbox } from "lucide-react";
import { ROLE_ADMINISTRADOR_DEL_DESPACHO } from "@/lib/auth/modules";
import { getSession } from "@/lib/auth/session-claims";
import { PageBreadcrumb } from "../page-breadcrumb";

export const metadata: Metadata = {
  title: "Registro de procesos | RUNPD",
};

/** Selector de las dos interfaces del Administrador del Despacho. */
export default function ProcesosPage() {
  return (
    <Suspense fallback={<ProcesosLandingSkeleton />}>
      <ProcesosLanding />
    </Suspense>
  );
}

async function ProcesosLanding() {
  const session = await getSession();
  if (!session) {
    redirect("/login");
  }
  if (!session.roles.includes(ROLE_ADMINISTRADOR_DEL_DESPACHO)) {
    redirect("/dashboard");
  }

  return (
    <div className="space-y-6">
      <PageBreadcrumb items={[{ label: "Registro de procesos de descongestión" }]} />

      <header className="space-y-1">
        <h1 className="text-2xl font-bold text-corporativo-azul">
          Registro de procesos de descongestión
        </h1>
        <p className="text-sm text-slate-500">
          Seleccione la interfaz que corresponde a su despacho en la medida de descongestión.
        </p>
      </header>

      <ul className="grid gap-5 sm:grid-cols-2">
        <li>
          <Link
            href="/dashboard/procesos/origen"
            className="group relative flex h-full flex-col gap-5 overflow-hidden rounded-2xl border border-corporativo-azul/10 bg-white p-6 shadow-sm transition-shadow hover:shadow-xl focus:outline-none focus-visible:ring-2 focus-visible:ring-corporativo-amarillo"
          >
            <div className="absolute inset-x-0 top-0 h-1 bg-linear-to-r from-corporativo-verde via-corporativo-amarillo to-corporativo-azul" />
            <span className="flex h-12 w-12 items-center justify-center rounded-xl bg-corporativo-azul text-white shadow-md">
              <ClipboardList className="h-6 w-6" />
            </span>
            <div className="flex-1 space-y-1">
              <div className="flex flex-wrap items-center gap-2">
                <h2 className="text-lg font-semibold text-corporativo-azul">Despacho origen</h2>
                <span className="rounded-full bg-corporativo-verde/15 px-2.5 py-0.5 text-xs font-medium text-corporativo-verde">
                  Disponible
                </span>
              </div>
              <p className="text-sm text-slate-600">
                Registre los procesos de la medida y envíelos al administrador del despacho destino.
              </p>
            </div>
            <span className="flex items-center gap-1 text-sm font-medium text-corporativo-azul">
              Abrir
              <ArrowRight className="h-4 w-4 transition-transform group-hover:translate-x-1" />
            </span>
          </Link>
        </li>

        <li>
          <div
            aria-disabled="true"
            className="relative flex h-full flex-col gap-5 overflow-hidden rounded-2xl border border-dashed border-slate-300 bg-white/70 p-6 text-slate-500"
          >
            <span className="flex h-12 w-12 items-center justify-center rounded-xl bg-slate-200 text-slate-500">
              <Inbox className="h-6 w-6" />
            </span>
            <div className="flex-1 space-y-1">
              <div className="flex flex-wrap items-center gap-2">
                <h2 className="text-lg font-semibold text-slate-600">Despacho destino</h2>
                <span className="rounded-full bg-corporativo-amarillo/40 px-2.5 py-0.5 text-xs font-medium text-corporativo-azul">
                  Próximamente
                </span>
              </div>
              <p className="text-sm text-slate-500">
                Recepción y seguimiento de los procesos enviados al despacho de descongestión.
              </p>
            </div>
            <span className="text-sm font-medium text-slate-400">Disponible en una próxima entrega</span>
          </div>
        </li>
      </ul>
    </div>
  );
}

function ProcesosLandingSkeleton() {
  return (
    <div role="status" className="space-y-6">
      <span className="sr-only">Cargando interfaces de procesos…</span>
      <div aria-hidden="true" className="animate-pulse space-y-6">
        <div className="h-4 w-56 rounded bg-slate-200" />
        <div className="space-y-2">
          <div className="h-8 w-80 rounded-lg bg-slate-200" />
          <div className="h-4 w-96 max-w-full rounded bg-slate-200" />
        </div>
        <div className="grid gap-5 sm:grid-cols-2">
          <div className="h-56 rounded-2xl bg-white" />
          <div className="h-56 rounded-2xl bg-white" />
        </div>
      </div>
    </div>
  );
}
