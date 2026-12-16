"use client";

import { useState, useTransition } from "react";
import { LogOut } from "lucide-react";
import { Button } from "@/components/ui/button";
import {
  AlertDialog,
  AlertDialogAction,
  AlertDialogCancel,
  AlertDialogContent,
  AlertDialogDescription,
  AlertDialogFooter,
  AlertDialogHeader,
  AlertDialogTitle,
  AlertDialogTrigger,
} from "@/components/ui/alert-dialog";
import { logout } from "./actions";

/**
 * Botón de cierre de sesión con confirmación.
 * El diálogo se cierra antes de llamar a la server action: si la navegación ocurre mientras
 * el diálogo sigue montado, Radix deja bloqueados los clics de la página (pointer-events: none).
 */
export function LogoutButton() {
  const [isOpen, setIsOpen] = useState(false);
  const [isPending, startTransition] = useTransition();

  /** Cierra el diálogo y, después, ejecuta el cierre de sesión en el servidor. */
  function confirmLogout() {
    setIsOpen(false);
    startTransition(() => logout());
  }

  return (
    <AlertDialog open={isOpen} onOpenChange={setIsOpen}>
      <AlertDialogTrigger asChild>
        <Button
          variant="ghost"
          disabled={isPending}
          aria-label="Cerrar sesión"
          title="Cerrar sesión"
          className="h-8 rounded-full px-2.5 text-sm font-medium text-red-100 hover:bg-red-500/15 hover:text-white sm:px-3"
        >
          <LogOut />
          <span className="hidden sm:inline">Cerrar sesión</span>
        </Button>
      </AlertDialogTrigger>
      <AlertDialogContent>
        <AlertDialogHeader>
          <AlertDialogTitle>¿Cerrar sesión?</AlertDialogTitle>
          <AlertDialogDescription>
            Tendrás que volver a iniciar sesión para acceder a Inicio.
          </AlertDialogDescription>
        </AlertDialogHeader>
        <AlertDialogFooter>
          <AlertDialogCancel>Cancelar</AlertDialogCancel>
          <AlertDialogAction onClick={confirmLogout}>Cerrar sesión</AlertDialogAction>
        </AlertDialogFooter>
      </AlertDialogContent>
    </AlertDialog>
  );
}
