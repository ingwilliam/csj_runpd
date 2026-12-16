/** Esqueleto de carga de la pantalla de procesos del despacho origen. */
export function ProcesosPanelSkeleton() {
  return (
    <div role="status" className="space-y-6">
      <span className="sr-only">Cargando procesos…</span>

      <div aria-hidden="true" className="animate-pulse space-y-6">
        <div className="h-4 w-64 rounded bg-slate-200" />

        <div className="h-64 rounded-3xl border border-corporativo-azul/10 bg-[#f8fbff]" />

        <div className="space-y-4 rounded-2xl border border-corporativo-azul/10 bg-white p-5">
          <div className="h-6 w-72 rounded bg-slate-200" />
          <div className="h-4 w-56 rounded bg-slate-200" />
          <div className="h-11 w-full max-w-xl rounded-xl bg-slate-200" />
          <div className="h-40 rounded-2xl bg-[#f8fbff]" />
        </div>

        <div className="space-y-4 rounded-2xl border border-corporativo-azul/10 bg-white p-5">
          <div className="h-6 w-64 rounded bg-slate-200" />
          <div className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
            <div className="h-11 w-full max-w-md rounded-lg bg-slate-200" />
            <div className="h-11 w-44 rounded-lg bg-slate-200" />
          </div>
          <div className="space-y-2 rounded-2xl border border-corporativo-azul/10 bg-[#f8fbff] p-4">
            {Array.from({ length: 6 }).map((_, index) => (
              <div key={index} className="flex items-center gap-4 py-3">
                <div className="h-10 w-10 rounded-xl bg-slate-200" />
                <div className="flex-1 space-y-2">
                  <div className="h-4 w-1/3 rounded bg-slate-200" />
                  <div className="h-3 w-1/4 rounded bg-slate-200" />
                </div>
                <div className="h-6 w-24 rounded-full bg-slate-200" />
              </div>
            ))}
          </div>
        </div>
      </div>
    </div>
  );
}
