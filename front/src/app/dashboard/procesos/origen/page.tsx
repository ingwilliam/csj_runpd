import { Suspense } from "react";
import type { Metadata } from "next";
import { ProcesosPanel } from "./procesos-panel";
import { ProcesosPanelSkeleton } from "./procesos-panel-skeleton";

export const metadata: Metadata = {
  title: "Procesos del despacho origen | RUNPD",
};

type SearchParams = Promise<Record<string, string | string[] | undefined>>;

/** Registro y envío de procesos del despacho origen. */
export default function ProcesosOrigenPage({ searchParams }: { searchParams: SearchParams }) {
  return (
    <Suspense fallback={<ProcesosPanelSkeleton />}>
      <ProcesosPanel searchParams={searchParams} />
    </Suspense>
  );
}
