"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";
import { LayoutDashboard, UserRound } from "lucide-react";
import { cn } from "cn";
import { BrandLogo } from "@/components/brand/brand-logo";
import { PageContainer } from "@/components/page-container";
import { LogoutButton } from "./logout-button";

/** Cabecera fija de las pantallas privadas. */
export function DashboardHeader() {
  const pathname = usePathname();
  const enPanel = pathname === "/dashboard";
  const enPerfil = pathname === "/dashboard/perfil";

  return (
    <header className="sticky top-0 z-40 overflow-hidden bg-corporativo-azul text-white shadow-md">
      <div
        aria-hidden="true"
        className="pointer-events-none absolute inset-0 z-0 bg-[radial-gradient(circle,rgba(255,255,255,0.10)_1px,transparent_1px)] bg-[length:24px_24px]"
      />

      <div className="relative z-10">
        <PageContainer className="flex min-h-22 items-center justify-between gap-3 px-4 py-3 sm:px-6 sm:py-4">
        <div className="flex min-w-0 items-center gap-3">
          <Link
            href="/dashboard"
            aria-label="Ir a Inicio"
            className="shrink-0 rounded-2xl bg-white/95 px-2 py-1.5 shadow-md ring-1 ring-white/20 transition-opacity hover:opacity-90"
          >
            <BrandLogo className="h-12 w-auto object-contain sm:h-14" />
          </Link>
          <div className="min-w-0">
            <p className="text-[10px] leading-[1.2] font-semibold tracking-tight text-white sm:text-sm lg:text-base">
              <span className="block">Registro Único Nacional</span>
              <span className="block text-corporativo-amarillo">de Procesos de Descongestión</span>
            </p>
          </div>
        </div>

        <nav
          aria-label="Navegación principal"
          className="flex shrink-0 items-center gap-1 sm:gap-1.5"
        >
          <Link
            href="/dashboard"
            aria-label="Ir a Inicio"
            aria-current={enPanel ? "page" : undefined}
            title="Inicio"
            className={navLinkClass(enPanel)}
          >
            <LayoutDashboard aria-hidden="true" className="h-4 w-4" />
            <span className="hidden sm:inline">Inicio</span>
          </Link>

          <Link
            href="/dashboard/perfil"
            aria-label="Ir a mi perfil"
            aria-current={enPerfil ? "page" : undefined}
            title="Mi perfil"
            className={navLinkClass(enPerfil)}
          >
            <UserRound aria-hidden="true" className="h-4 w-4" />
            <span className="hidden sm:inline">Mi perfil</span>
          </Link>

          <LogoutButton />
        </nav>
        </PageContainer>

        <div
          aria-hidden="true"
          className="h-1 w-full bg-linear-to-r from-corporativo-verde via-corporativo-amarillo to-corporativo-azul"
        />
      </div>
    </header>
  );
}

/** Clases de los enlaces de navegación según si corresponden a la ruta actual. */
function navLinkClass(activo: boolean): string {
  return cn(
    "inline-flex h-8 items-center gap-2 rounded-full px-2.5 text-sm font-medium transition-colors sm:px-3",
    activo
      ? "bg-white text-corporativo-azul shadow-sm"
      : "text-white/75 hover:bg-white/10 hover:text-white",
  );
}
