const ESTADO_CLASSES: Record<string, string> = {
  Creada: "bg-corporativo-verde/15 text-corporativo-verde",
  Notificada: "bg-corporativo-amarillo/40 text-corporativo-azul",
  Inactiva: "bg-red-50 text-red-600",
};

/** Indicador del estado funcional de la medida. */
export function MedidaEstadoBadge({ estado }: { estado: string }) {
  return (
    <span
      className={`rounded-full px-2.5 py-0.5 text-xs font-medium ${
        ESTADO_CLASSES[estado] ?? "bg-slate-100 text-slate-600"
      }`}
    >
      {estado}
    </span>
  );
}

/** Indicador de estado de la medida: Activa o Inactiva. */
export function MedidaStatusBadge({ activo }: { activo: boolean }) {
  return activo ? (
    <span className="rounded-full bg-corporativo-verde/15 px-2.5 py-0.5 text-xs font-medium text-corporativo-verde">
      Activa
    </span>
  ) : (
    <span className="rounded-full bg-slate-200 px-2.5 py-0.5 text-xs font-medium text-slate-600">
      Inactiva
    </span>
  );
}
