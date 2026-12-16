import type { ReactNode } from "react";
import { Sparkles } from "lucide-react";
import { DashboardSummaryCard } from "./dashboard-summary-card";

type WelcomeBannerProps = {
  context: ReactNode;
};

/** Bienvenida del panel: usa la tarjeta principal compartida con el perfil. */
export function WelcomeBanner({ context }: WelcomeBannerProps) {
  return (
    <DashboardSummaryCard
      icon={<Sparkles className="h-7 w-7" />}
      title="¡Bienvenido al RUNPD!"
      subtitle="Has iniciado sesión correctamente. Elige un módulo para comenzar."
      context={context}
    />
  );
}
