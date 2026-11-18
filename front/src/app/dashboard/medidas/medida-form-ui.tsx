import type { ReactNode } from "react";
import { cn } from "cn";
import { Label } from "@/components/ui/label";

/** Mensaje de validación que se muestra debajo de un campo. */
export function MensajeError({ children }: { children: ReactNode }) {
  return (
    <p role="alert" className="text-xs font-medium text-red-600">
      {children}
    </p>
  );
}

/** Sección visual del formulario con su título. */
export function FormSection({ titulo, children }: { titulo: string; children: ReactNode }) {
  return (
    <section className="space-y-3">
      <h3 className="border-b border-slate-100 pb-2 text-sm font-semibold text-corporativo-azul">
        {titulo}
      </h3>
      {children}
    </section>
  );
}

/** Etiqueta, control y texto de ayuda de un campo del formulario. */
export function Field({
  label,
  htmlFor,
  required = false,
  hint,
  className,
  children,
}: {
  label: string;
  htmlFor: string;
  required?: boolean;
  hint?: string;
  className?: string;
  children: ReactNode;
}) {
  return (
    <div className={cn("space-y-2", className)}>
      <Label htmlFor={htmlFor}>
        {label}
        {required && <span className="text-red-500"> *</span>}
      </Label>
      {children}
      {hint && <p className="text-xs text-slate-500">{hint}</p>}
    </div>
  );
}
