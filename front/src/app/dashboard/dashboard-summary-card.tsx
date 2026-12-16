"use client";

import type { ReactNode } from "react";
import { motion, useReducedMotion } from "motion/react";
import { cn } from "cn";

type DashboardSummaryCardProps = {
  icon: ReactNode;
  title: string;
  subtitle: string;
  context: ReactNode;
  /** Permite que título y subtítulo ocupen varias líneas en pantallas que lo necesiten. */
  allowWrap?: boolean;
};

/** Tarjeta principal compartida por la bienvenida y el perfil, con la misma altura y animación. */
export function DashboardSummaryCard({
  icon,
  title,
  subtitle,
  context,
  allowWrap = false,
}: DashboardSummaryCardProps) {
  const shouldReduceMotion = useReducedMotion();

  return (
    <motion.section
      initial={shouldReduceMotion ? false : { opacity: 0, y: 16 }}
      animate={{ opacity: 1, y: 0 }}
      transition={{ duration: 0.5, ease: "easeOut" }}
      className="relative overflow-hidden rounded-3xl border border-corporativo-azul/10 bg-[#f8fbff] p-6 text-slate-800 shadow-lg sm:p-8"
    >
      <div
        aria-hidden="true"
        className="absolute inset-x-0 top-0 h-1 bg-linear-to-r from-corporativo-verde via-corporativo-amarillo to-corporativo-azul"
      />

      {/* Formas decorativas: no aportan contenido, por eso se ocultan a los lectores de pantalla. */}
      <div aria-hidden="true" className="absolute -top-16 -right-10 h-56 w-56 rounded-full bg-corporativo-azul/5 blur-3xl" />
      <div aria-hidden="true" className="absolute -bottom-20 left-1/3 h-48 w-48 rounded-full bg-corporativo-amarillo/15 blur-3xl" />

      <div className="relative space-y-5">
        <div className="flex items-center gap-5">
          <span className="flex h-14 w-14 shrink-0 items-center justify-center rounded-2xl bg-corporativo-amarillo text-corporativo-azul shadow-sm ring-1 ring-corporativo-amarillo/50">
            {icon}
          </span>
          <div className="min-w-0 space-y-1">
            <h1
              className={cn(
                "text-2xl font-bold tracking-tight text-corporativo-azul",
                !allowWrap && "truncate",
              )}
            >
              {title}
            </h1>
            <p className={cn("text-slate-600", !allowWrap && "truncate")}>{subtitle}</p>
          </div>
        </div>

        <div className="w-full">{context}</div>
      </div>
    </motion.section>
  );
}
