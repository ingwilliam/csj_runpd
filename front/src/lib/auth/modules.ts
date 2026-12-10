/** Rol con acceso a la administración de usuarios; el backend exige el mismo rol en GET /api/usuarios. */
export const ROLE_ADMINISTRADOR_DEL_SISTEMA = "Administrador del sistema";

/** Rol que administra un consejo seccional; exige un consejo asignado al usuario. */
export const ROLE_ADMINISTRADOR_DEL_CONSEJO_SECCIONAL = "Administrador del Consejo Seccional";

/** Rol que administra un despacho; puede tener un consejo seccional asignado de forma opcional. */
export const ROLE_ADMINISTRADOR_DEL_DESPACHO = "Administrador del Despacho";

/** Rol que administra la UDAE y único autorizado a escribir despachos. */
export const ROLE_ADMINISTRADOR_UDAE = "Administrador de la UDAE";

/** Rol de solo lectura del sistema. */
export const ROLE_CONSULTA = "Consulta";

/** Módulo del panel visible para los usuarios que tengan alguno de sus roles. */
export type AppModule = {
  id: string;
  title: string;
  description: string;
  href: string;
  roles: string[];
};

/** Catálogo de módulos del panel. */
export const MODULES: AppModule[] = [
  {
    id: "usuarios",
    title: "Administración de usuarios",
    description: "Administra los usuarios, sus roles y su estado.",
    href: "/dashboard/usuarios",
    roles: [ROLE_ADMINISTRADOR_DEL_SISTEMA],
  },
  {
    id: "despachos",
    title: "Administración de despachos",
    description: "Consulta y administra los despachos judiciales registrados.",
    href: "/dashboard/despachos",
    roles: [ROLE_ADMINISTRADOR_UDAE, ROLE_CONSULTA, ROLE_ADMINISTRADOR_DEL_SISTEMA],
  },
  {
    id: "medidas",
    title: "Gestión de medidas de descongestión",
    description: "Registra y consulta las medidas de descongestión del consejo seccional.",
    href: "/dashboard/medidas",
    roles: [ROLE_ADMINISTRADOR_DEL_CONSEJO_SECCIONAL, ROLE_ADMINISTRADOR_DEL_SISTEMA],
  },
  {
    id: "procesos",
    title: "Registro de procesos de descongestión",
    description: "Registra y envía los procesos de las medidas asignadas a su despacho.",
    href: "/dashboard/procesos",
    roles: [ROLE_ADMINISTRADOR_DEL_DESPACHO],
  },
];

/**
 * Obtiene los módulos a los que tiene acceso un usuario con los roles indicados.
 * @param roles Roles del usuario según el token.
 * @returns Módulos cuyo rol coincide con alguno del usuario, en el orden del catálogo.
 */
export function getModulesForRoles(roles: string[]): AppModule[] {
  return MODULES.filter((module) => module.roles.some((role) => roles.includes(role)));
}
