import { Suspense } from "react";
import type { Metadata } from "next";
import { DashboardContext, DashboardContextSkeleton } from "./dashboard-identity";
import { DashboardModules } from "./module-cards";
import { ModuleCardsSkeleton } from "./module-cards-skeleton";
import { WelcomeBanner } from "./welcome-banner";

export const metadata: Metadata = {
  title: "Inicio | RUNPD",
};

/** Panel principal: muestra los módulos permitidos según los roles del usuario. */
export default function DashboardPage() {
  return (
    <div className="space-y-6">
      <WelcomeBanner
        context={
          <Suspense fallback={<DashboardContextSkeleton />}>
            <DashboardContext />
          </Suspense>
        }
      />
      <Suspense fallback={<ModuleCardsSkeleton />}>
        <DashboardModules />
      </Suspense>
    </div>
  );
}
