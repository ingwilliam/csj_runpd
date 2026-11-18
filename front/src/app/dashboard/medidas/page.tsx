import { Suspense } from "react";
import type { Metadata } from "next";
import { MedidasPanel } from "./medidas-panel";

export const metadata: Metadata = {
  title: "Medidas de descongestión | RUNPD",
};

type SearchParams = Promise<Record<string, string | string[] | undefined>>;

/** Gestión de medidas de descongestión. La valida el rol en `MedidasPanel`. */
export default function MedidasPage({ searchParams }: { searchParams: SearchParams }) {
  return (
    <Suspense fallback={<div className="h-40 animate-pulse rounded-2xl bg-white" />}>
      <MedidasPanel searchParams={searchParams} />
    </Suspense>
  );
}
