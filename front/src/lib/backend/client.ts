import type {
  ActualizarDespachoRequest,
  ActualizarPerfilRequest,
  ActualizarProcesoRequest,
  ActualizarRolesRequest,
  ActualizarUsuarioRequest,
  CambiarContrasenaRequest,
  CatalogosProcesos,
  Circuito,
  CrearDespachoRequest,
  CrearProcesoRequest,
  ConsejoSeccional,
  CrearUsuarioRequest,
  Departamento,
  Despacho,
  DespachoOpcion,
  DespachosPaginados,
  DespachoProceso,
  Distrito,
  Entidad,
  EnvioProcesosRequest,
  EnvioProcesosResponse,
  Especialidad,
  Jurisdiccion,
  ListarDespachosParams,
  ListarMedidasParams,
  ListarProcesosParams,
  ListarUsuariosParams,
  LoginRequest,
  LoginResponse,
  MedidaDetalle,
  MedidaOrigen,
  MedidasPaginadas,
  Municipio,
  OpcionesMedidas,
  Perfil,
  Proceso,
  ProcesosPaginados,
  RecuperarContrasenaRequest,
  ResolverTerritorioResponse,
  Rol,
  SolicitudAdministradorRequest,
  SubEspecialidad,
  Usuario,
  UsuariosPaginados,
} from "@/lib/backend/types";

/** Error devuelto por el backend con un código HTTP y un mensaje listo para mostrar al usuario. */
export class BackendError extends Error {
  /**
   * @param status Código HTTP devuelto por el backend.
   * @param message Mensaje en español apto para la interfaz.
   */
  constructor(
    readonly status: number,
    message: string,
  ) {
    super(message);
    this.name = "BackendError";
  }
}

/**
 * Solicita una contraseña temporal para el correo indicado. El backend responde igual
 * exista o no el correo, así que el resultado no revela si la cuenta está registrada.
 * @param datos Correo de la cuenta.
 * @returns Mensaje genérico enviado por el backend.
 * @throws {BackendError} Si el backend rechaza la solicitud (400) u otro error HTTP.
 * @throws {Error} Si falta la variable de entorno API_URL o no hay conexión con el backend.
 */
export async function recuperarContrasenaInBackend(
  datos: RecuperarContrasenaRequest,
): Promise<string> {
  const response = await fetch(`${getApiUrl()}/autenticacion/recuperar-contrasena`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
      Accept: "application/json",
    },
    body: JSON.stringify(datos),
    cache: "no-store",
  });

  if (!response.ok) {
    throw new BackendError(
      response.status,
      await getErrorMessage(response, "No se pudo procesar la solicitud. Intenta más tarde."),
    );
  }

  const body = (await response.json()) as { mensaje?: unknown };
  return typeof body.mensaje === "string" ? body.mensaje : "Revisa tu correo electrónico.";
}

/**
 * Autentica un usuario contra el backend.
 * @param credentials Correo y contraseña ya validados.
 * @returns Token de acceso y su fecha de expiración.
 * @throws {BackendError} Si el backend responde con un error HTTP.
 * @throws {Error} Si falta la variable de entorno API_URL o no hay conexión con el backend.
 */
export async function loginInBackend(
  credentials: LoginRequest,
): Promise<LoginResponse> {
  const response = await fetch(`${getApiUrl()}/autenticacion/login`, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
      Accept: "application/json",
    },
    body: JSON.stringify(credentials),
    cache: "no-store",
  });

  if (!response.ok) {
    throw new BackendError(response.status, getLoginErrorMessage(response.status));
  }

  return (await response.json()) as LoginResponse;
}

/**
 * Obtiene una página de usuarios. Requiere el rol "Administrador del sistema" en el token.
 * @param accessToken Token de la sesión, enviado como Bearer.
 * @param params Página, tamaño, búsqueda y estado solicitados.
 * @returns La página de usuarios y los totales del listado.
 * @throws {BackendError} Si el backend responde con un error HTTP (400, 401, 403, etc.).
 * @throws {Error} Si falta la variable de entorno API_URL o no hay conexión con el backend.
 */
export async function listUsuariosInBackend(
  accessToken: string,
  params: ListarUsuariosParams = {},
): Promise<UsuariosPaginados> {
  const query = new URLSearchParams();
  query.set("pagina", String(params.pagina ?? 1));
  if (params.tamano !== undefined) {
    query.set("tamano", String(params.tamano));
  }
  const busqueda = params.busqueda?.trim();
  if (busqueda) {
    query.set("busqueda", busqueda);
  }
  if (params.estado && params.estado !== "todos") {
    query.set("estado", params.estado);
  }

  const response = await requestUsuarios(accessToken, `?${query.toString()}`);
  return (await response.json()) as UsuariosPaginados;
}

/**
 * Obtiene un usuario por su identificador.
 * @param accessToken Token de la sesión, enviado como Bearer.
 * @param id Identificador del usuario.
 * @returns El usuario solicitado con sus roles.
 * @throws {BackendError} Si el backend responde con un error HTTP.
 */
export async function getUsuarioInBackend(accessToken: string, id: string): Promise<Usuario> {
  const response = await requestUsuarios(accessToken, `/${encodeURIComponent(id)}`);
  return (await response.json()) as Usuario;
}

/**
 * Crea un usuario y le asigna los roles indicados en la misma petición.
 * @param accessToken Token de la sesión, enviado como Bearer.
 * @param datos Datos personales, correo, contraseña y roles opcionales.
 * @returns El usuario creado.
 * @throws {BackendError} Si el correo ya existe o algún rol no es válido.
 */
export async function createUsuarioInBackend(
  accessToken: string,
  datos: CrearUsuarioRequest,
): Promise<Usuario> {
  const response = await requestUsuarios(accessToken, "", {
    method: "POST",
    body: JSON.stringify(datos),
  });
  return (await response.json()) as Usuario;
}

/**
 * Actualiza los datos de un usuario. Si se envían roles, se reemplazan en la misma petición.
 * @param accessToken Token de la sesión, enviado como Bearer.
 * @param id Identificador del usuario.
 * @param datos Datos nuevos y roles opcionales.
 * @returns El usuario actualizado.
 * @throws {BackendError} Si el usuario no existe o los datos no son válidos.
 */
export async function updateUsuarioInBackend(
  accessToken: string,
  id: string,
  datos: ActualizarUsuarioRequest,
): Promise<Usuario> {
  const response = await requestUsuarios(accessToken, `/${encodeURIComponent(id)}`, {
    method: "PUT",
    body: JSON.stringify(datos),
  });
  return (await response.json()) as Usuario;
}

/**
 * Reemplaza los roles activos asignados a un usuario y, si se envían, su consejo y despacho.
 * @param accessToken Token de la sesión, enviado como Bearer.
 * @param id Identificador del usuario.
 * @param datos Roles, consejo y despacho finales del usuario.
 * @returns El usuario actualizado.
 * @throws {BackendError} Si el usuario no existe o algún rol, consejo o despacho no es válido.
 */
export async function updateUsuarioRolesInBackend(
  accessToken: string,
  id: string,
  datos: ActualizarRolesRequest,
): Promise<Usuario> {
  const response = await requestUsuarios(accessToken, `/${encodeURIComponent(id)}/roles`, {
    method: "PUT",
    body: JSON.stringify(datos),
  });
  return (await response.json()) as Usuario;
}

/**
 * Activa o desactiva un usuario sin borrar su registro.
 * @param accessToken Token de la sesión, enviado como Bearer.
 * @param id Identificador del usuario.
 * @param activo Nuevo estado activo.
 * @returns El usuario actualizado.
 * @throws {BackendError} Si el usuario no existe o dejaría el sistema sin administradores.
 */
export async function changeUsuarioActivoInBackend(
  accessToken: string,
  id: string,
  activo: boolean,
): Promise<Usuario> {
  const response = await requestUsuarios(
    accessToken,
    `/${encodeURIComponent(id)}/activo/${activo}`,
    { method: "PATCH" },
  );
  return (await response.json()) as Usuario;
}

/**
 * Obtiene el catálogo completo de roles, incluidos los desactivados.
 * @param accessToken Token de la sesión, enviado como Bearer.
 * @returns Los roles ordenados por nombre.
 * @throws {BackendError} Si el backend responde con un error HTTP.
 */
export async function listRolesInBackend(accessToken: string): Promise<Rol[]> {
  const response = await fetch(`${getApiUrl()}/roles`, {
    headers: {
      Accept: "application/json",
      Authorization: `Bearer ${accessToken}`,
    },
    cache: "no-store",
  });

  if (!response.ok) {
    throw new BackendError(
      response.status,
      await getErrorMessage(response, "No se pudieron cargar los roles. Intenta más tarde."),
    );
  }

  return (await response.json()) as Rol[];
}

/**
 * Obtiene una página de despachos.
 * @param accessToken Token de la sesión, enviado como Bearer.
 * @param params Página, tamaño, búsqueda y estado solicitados.
 * @returns La página de despachos y los totales del listado.
 * @throws {BackendError} Si el backend responde con un error HTTP (400, 401, 403, etc.).
 */
export async function listDespachosInBackend(
  accessToken: string,
  params: ListarDespachosParams = {},
): Promise<DespachosPaginados> {
  const query = new URLSearchParams();
  query.set("pagina", String(params.pagina ?? 1));
  if (params.tamano !== undefined) {
    query.set("tamano", String(params.tamano));
  }
  const busqueda = params.busqueda?.trim();
  if (busqueda) {
    query.set("busqueda", busqueda);
  }
  if (params.estado && params.estado !== "todos") {
    query.set("estado", params.estado);
  }

  const response = await requestDespachos(accessToken, `?${query.toString()}`);
  return (await response.json()) as DespachosPaginados;
}

/**
 * Obtiene los despachos activos de un consejo seccional para poblarlos en un selector.
 * Omite los despachos que ya tienen administrador, salvo el del usuario que se edita.
 * @param accessToken Token de la sesión, enviado como Bearer.
 * @param consejoSeccionalId Identificador del consejo seccional.
 * @param usuarioId Usuario que se edita; su despacho actual se conserva en la lista.
 * @returns Los despachos disponibles del consejo, ordenados por código.
 * @throws {BackendError} Si el backend responde con un error HTTP.
 */
export async function listDespachosOpcionesInBackend(
  accessToken: string,
  consejoSeccionalId: string,
  usuarioId?: string,
): Promise<DespachoOpcion[]> {
  const query = new URLSearchParams({ consejoSeccionalId });
  if (usuarioId) {
    query.set("usuarioId", usuarioId);
  }
  const response = await requestDespachos(accessToken, `/opciones?${query.toString()}`);
  return (await response.json()) as DespachoOpcion[];
}

/**
 * Obtiene un despacho por su identificador.
 * @param accessToken Token de la sesión, enviado como Bearer.
 * @param id Identificador del despacho.
 * @returns El despacho solicitado.
 * @throws {BackendError} Si el backend responde con un error HTTP.
 */
export async function getDespachoInBackend(accessToken: string, id: string): Promise<Despacho> {
  const response = await requestDespachos(accessToken, `/${encodeURIComponent(id)}`);
  return (await response.json()) as Despacho;
}

/**
 * Crea un despacho nuevo.
 * @param accessToken Token de la sesión, enviado como Bearer.
 * @param datos Datos del despacho.
 * @returns El despacho creado.
 * @throws {BackendError} Si una relación no es válida o el código ya existe.
 */
export async function createDespachoInBackend(
  accessToken: string,
  datos: CrearDespachoRequest,
): Promise<Despacho> {
  const response = await requestDespachos(accessToken, "", {
    method: "POST",
    body: JSON.stringify(datos),
  });
  return (await response.json()) as Despacho;
}

/**
 * Actualiza los datos de un despacho.
 * @param accessToken Token de la sesión, enviado como Bearer.
 * @param id Identificador del despacho.
 * @param datos Datos nuevos del despacho.
 * @returns El despacho actualizado.
 * @throws {BackendError} Si el despacho no existe, una relación no es válida o el código está duplicado.
 */
export async function updateDespachoInBackend(
  accessToken: string,
  id: string,
  datos: ActualizarDespachoRequest,
): Promise<Despacho> {
  const response = await requestDespachos(accessToken, `/${encodeURIComponent(id)}`, {
    method: "PUT",
    body: JSON.stringify(datos),
  });
  return (await response.json()) as Despacho;
}

/**
 * Activa o desactiva un despacho sin borrar su registro.
 * @param accessToken Token de la sesión, enviado como Bearer.
 * @param id Identificador del despacho.
 * @param activo Nuevo estado activo.
 * @returns El despacho actualizado.
 * @throws {BackendError} Si el despacho no existe o el usuario no tiene permiso.
 */
export async function changeDespachoActivoInBackend(
  accessToken: string,
  id: string,
  activo: boolean,
): Promise<Despacho> {
  const response = await requestDespachos(
    accessToken,
    `/${encodeURIComponent(id)}/activo/${activo}`,
    { method: "PATCH" },
  );
  return (await response.json()) as Despacho;
}

/**
 * Envía una petición a los endpoints de despachos y lanza `BackendError` si falla.
 * @param accessToken Token de la sesión.
 * @param subruta Sufijo de la ruta de despachos (por ejemplo "/{id}").
 * @param init Opciones extra de la petición.
 * @returns La respuesta exitosa.
 */
async function requestDespachos(
  accessToken: string,
  subruta: string,
  init: Pick<RequestInit, "method" | "body"> = {},
): Promise<Response> {
  const response = await fetch(`${getApiUrl()}/despachos${subruta}`, {
    ...init,
    headers: {
      Accept: "application/json",
      ...(typeof init.body === "string" ? { "Content-Type": "application/json" } : {}),
      Authorization: `Bearer ${accessToken}`,
    },
    cache: "no-store",
  });

  if (!response.ok) {
    throw new BackendError(
      response.status,
      await getErrorMessage(response, "No se pudo completar la operación. Intenta más tarde.", {
        forbidden: "No tienes permiso para administrar despachos.",
        notFound: "No se encontró el despacho solicitado.",
        conflict: "La operación no se puede completar con el estado actual del despacho.",
      }),
    );
  }

  return response;
}

/**
 * Obtiene una página de medidas. El backend limita los resultados al consejo del usuario,
 * salvo al Administrador del sistema, que ve todos.
 * @param accessToken Token de la sesión, enviado como Bearer.
 * @param params Página, tamaño y búsqueda por número de acuerdo.
 * @returns La página de medidas.
 * @throws {BackendError} Si el backend responde con un error HTTP.
 */
export async function listMedidasInBackend(
  accessToken: string,
  params: ListarMedidasParams = {},
): Promise<MedidasPaginadas> {
  const query = new URLSearchParams({
    pagina: String(params.pagina ?? 1),
    tamano: String(params.tamano ?? 20),
  });
  const busqueda = params.busqueda?.trim();
  if (busqueda) {
    query.set("busqueda", busqueda);
  }
  if (params.estado && params.estado !== "todos") {
    query.set("estado", params.estado);
  }

  const response = await requestMedidas(accessToken, `?${query.toString()}`);
  return (await response.json()) as MedidasPaginadas;
}

/**
 * Obtiene el detalle de una medida con sus distribuciones y administradores.
 * @param accessToken Token de la sesión, enviado como Bearer.
 * @param id Identificador de la medida.
 * @returns El detalle de la medida.
 * @throws {BackendError} Si la medida no existe o el backend responde con otro error HTTP.
 */
export async function getMedidaInBackend(accessToken: string, id: string): Promise<MedidaDetalle> {
  const response = await requestMedidas(accessToken, `/${encodeURIComponent(id)}`);
  return (await response.json()) as MedidaDetalle;
}

/**
 * Actualiza una medida con sus datos, archivos opcionales, distribuciones y administradores.
 * @param accessToken Token de la sesión, enviado como Bearer.
 * @param id Identificador de la medida.
 * @param formulario Formulario multipart con los datos y los archivos que se quieran reemplazar.
 * @throws {BackendError} Si la medida está inactiva (409), los datos no son válidos (400) u otro error HTTP.
 */
export async function updateMedidaInBackend(
  accessToken: string,
  id: string,
  formulario: FormData,
): Promise<void> {
  await requestMedidas(accessToken, `/${encodeURIComponent(id)}`, {
    method: "PUT",
    body: formulario,
  });
}

/**
 * Solicita al backend el archivo del acuerdo o de la resolución de una medida.
 * @param accessToken Token de la sesión, enviado como Bearer.
 * @param id Identificador de la medida.
 * @param tipo Tipo de archivo: `acuerdo` o `resolucion`.
 * @returns La respuesta con el archivo, sin leerla, para reenviarla al navegador.
 * @throws {BackendError} Si el archivo no existe (404) u otro error HTTP.
 */
export async function getMedidaArchivoInBackend(
  accessToken: string,
  id: string,
  tipo: "acuerdo" | "resolucion",
): Promise<Response> {
  return requestMedidas(
    accessToken,
    `/${encodeURIComponent(id)}/archivos/${encodeURIComponent(tipo)}`,
  );
}

/**
 * Activa o inactiva una medida sin borrar su registro.
 * @param accessToken Token de la sesión, enviado como Bearer.
 * @param id Identificador de la medida.
 * @param activo Nuevo estado activo: `true` para activar, `false` para inactivar.
 * @returns La medida actualizada.
 * @throws {BackendError} Si la medida no existe o el usuario no tiene permiso.
 */
export async function changeMedidaActivoInBackend(
  accessToken: string,
  id: string,
  activo: boolean,
): Promise<MedidaDetalle> {
  const response = await requestMedidas(
    accessToken,
    `/${encodeURIComponent(id)}/activo/${activo}`,
    { method: "PATCH" },
  );
  return (await response.json()) as MedidaDetalle;
}

/**
 * Notifica una medida de descongestión enviando correos a cada despacho involucrado.
 * @param accessToken Token de la sesión, enviado como Bearer.
 * @param id Identificador de la medida.
 * @param reenvio Indica si es un reenvío de la notificación.
 * @throws {BackendError} Si la medida no está en estado "Creada" o el usuario no tiene permiso.
 */
export async function notificarMedidaInBackend(
  accessToken: string,
  id: string,
  reenvio: boolean,
): Promise<void> {
  await requestMedidas(
    accessToken,
    `/${encodeURIComponent(id)}/notificar`,
    {
      method: "POST",
      body: JSON.stringify({ reenvio }),
    },
  );
}

/**
 * Envía una petición al recurso de medidas y convierte los errores HTTP en `BackendError`.
 * @param accessToken Token de la sesión, enviado como Bearer.
 * @param subruta Ruta a añadir después de /medidas, incluido el query string si aplica.
 * @param init Método y cuerpo de la petición; sin cuerpo se envía GET.
 * @returns La respuesta exitosa.
 * @throws {BackendError} Si el backend responde con un error HTTP.
 */
async function requestMedidas(
  accessToken: string,
  subruta: string,
  init: Pick<RequestInit, "method" | "body"> = {},
): Promise<Response> {
  const response = await fetch(`${getApiUrl()}/medidas${subruta}`, {
    ...init,
    headers: {
      Accept: "application/json",
      ...(typeof init.body === "string" ? { "Content-Type": "application/json" } : {}),
      Authorization: `Bearer ${accessToken}`,
    },
    cache: "no-store",
  });

  if (!response.ok) {
    throw new BackendError(
      response.status,
      await getErrorMessage(response, "No se pudo completar la operación. Intenta más tarde.", {
        forbidden: "No tienes permiso para consultar medidas.",
        notFound: "No se encontró la medida solicitada.",
        conflict: "La medida está inactiva o el número de acuerdo ya existe.",
      }),
    );
  }

  return response;
}

/**
 * Obtiene los despachos origen que el usuario administra en alguna medida.
 * @param accessToken Token de la sesión, enviado como Bearer.
 * @returns Los despachos origen disponibles.
 * @throws {BackendError} Si el backend responde con un error HTTP.
 */
export async function listDespachosOrigenInBackend(
  accessToken: string,
): Promise<DespachoProceso[]> {
  const response = await requestProcesos(accessToken, "/despachos");
  return (await response.json()) as DespachoProceso[];
}

/**
 * Obtiene las medidas notificadas y vigentes donde el usuario administra un despacho origen.
 * @param accessToken Token de la sesión, enviado como Bearer.
 * @returns Las medidas disponibles para registrar procesos.
 * @throws {BackendError} Si el backend responde con un error HTTP.
 */
export async function listMedidasOrigenInBackend(
  accessToken: string,
): Promise<MedidaOrigen[]> {
  const response = await requestProcesos(accessToken, "/medidas");
  return (await response.json()) as MedidaOrigen[];
}

/**
 * Obtiene una página de procesos de una medida para el despacho origen.
 * @param accessToken Token de la sesión, enviado como Bearer.
 * @param medidaId Identificador de la medida.
 * @param despachoOrigenId Identificador del despacho origen.
 * @param params Página, tamaño y búsqueda solicitados.
 * @returns La página de procesos.
 * @throws {BackendError} Si el backend responde con un error HTTP.
 */
export async function listProcesosInBackend(
  accessToken: string,
  medidaId: string,
  despachoOrigenId: string,
  params: ListarProcesosParams = {},
): Promise<ProcesosPaginados> {
  const query = new URLSearchParams({
    pagina: String(params.pagina ?? 1),
    tamano: String(params.tamano ?? 20),
  });
  const busqueda = params.busqueda?.trim();
  if (busqueda) {
    query.set("busqueda", busqueda);
  }

  const response = await requestProcesos(
    accessToken,
    `/medidas/${encodeURIComponent(medidaId)}/despachos/${encodeURIComponent(despachoOrigenId)}/procesos?${query.toString()}`,
  );
  return (await response.json()) as ProcesosPaginados;
}

/**
 * Obtiene el detalle de un proceso registrado por el despacho origen.
 * @param accessToken Token de la sesión, enviado como Bearer.
 * @param id Identificador del proceso.
 * @returns El proceso solicitado.
 * @throws {BackendError} Si el backend responde con un error HTTP.
 */
export async function getProcesoInBackend(accessToken: string, id: string): Promise<Proceso> {
  const response = await requestProcesos(accessToken, `/${encodeURIComponent(id)}`);
  return (await response.json()) as Proceso;
}

/**
 * Registra un proceso pendiente de envío.
 * @param accessToken Token de la sesión, enviado como Bearer.
 * @param medidaId Identificador de la medida.
 * @param despachoOrigenId Identificador del despacho origen.
 * @param datos Datos del proceso y sus partes.
 * @returns El proceso creado.
 * @throws {BackendError} Si el cupo está lleno, el código existe o los datos no son válidos.
 */
export async function createProcesoInBackend(
  accessToken: string,
  medidaId: string,
  despachoOrigenId: string,
  datos: CrearProcesoRequest,
): Promise<Proceso> {
  const response = await requestProcesos(
    accessToken,
    `/medidas/${encodeURIComponent(medidaId)}/despachos/${encodeURIComponent(despachoOrigenId)}/procesos`,
    { method: "POST", body: JSON.stringify(datos) },
  );
  return (await response.json()) as Proceso;
}

/**
 * Actualiza un proceso pendiente de envío.
 * @param accessToken Token de la sesión, enviado como Bearer.
 * @param id Identificador del proceso.
 * @param datos Datos nuevos del proceso y sus partes.
 * @returns El proceso actualizado.
 * @throws {BackendError} Si el proceso ya fue enviado o los datos no son válidos.
 */
export async function updateProcesoInBackend(
  accessToken: string,
  id: string,
  datos: ActualizarProcesoRequest,
): Promise<Proceso> {
  const response = await requestProcesos(accessToken, `/${encodeURIComponent(id)}`, {
    method: "PUT",
    body: JSON.stringify(datos),
  });
  return (await response.json()) as Proceso;
}

/**
 * Elimina lógicamente un proceso pendiente de envío.
 * @param accessToken Token de la sesión, enviado como Bearer.
 * @param id Identificador del proceso.
 * @throws {BackendError} Si el proceso ya fue enviado o no existe.
 */
export async function deleteProcesoInBackend(accessToken: string, id: string): Promise<void> {
  await requestProcesos(accessToken, `/${encodeURIComponent(id)}`, { method: "DELETE" });
}

/**
 * Envía procesos pendientes al administrador del despacho destino.
 * @param accessToken Token de la sesión, enviado como Bearer.
 * @param medidaId Identificador de la medida.
 * @param despachoOrigenId Identificador del despacho origen.
 * @param datos Distribución, procesos seleccionados y nota.
 * @returns El resultado del envío.
 * @throws {BackendError} Si falla el correo, falta el administrador destino o los procesos no están pendientes.
 */
export async function enviarProcesosInBackend(
  accessToken: string,
  medidaId: string,
  despachoOrigenId: string,
  datos: EnvioProcesosRequest,
): Promise<EnvioProcesosResponse> {
  const response = await requestProcesos(
    accessToken,
    `/medidas/${encodeURIComponent(medidaId)}/despachos/${encodeURIComponent(despachoOrigenId)}/envios`,
    { method: "POST", body: JSON.stringify(datos) },
  );
  return (await response.json()) as EnvioProcesosResponse;
}

/**
 * Obtiene los catálogos fijos del formulario de procesos.
 * @param accessToken Token de la sesión, enviado como Bearer.
 * @returns Estados procesales, tipos de persona y roles de parte.
 * @throws {BackendError} Si el backend responde con un error HTTP.
 */
export async function listCatalogosProcesosInBackend(
  accessToken: string,
): Promise<CatalogosProcesos> {
  const response = await requestProcesos(accessToken, "/catalogos");
  return (await response.json()) as CatalogosProcesos;
}

/**
 * Envía una petición al recurso de procesos y convierte los errores HTTP en `BackendError`.
 * @param accessToken Token de la sesión.
 * @param subruta Ruta a añadir después de /procesos, incluido el query string si aplica.
 * @param init Método y cuerpo de la petición; sin cuerpo se envía GET.
 * @returns La respuesta exitosa.
 * @throws {BackendError} Si el backend responde con un error HTTP.
 */
async function requestProcesos(
  accessToken: string,
  subruta: string,
  init: Pick<RequestInit, "method" | "body"> = {},
): Promise<Response> {
  const response = await fetch(`${getApiUrl()}/procesos${subruta}`, {
    ...init,
    headers: {
      Accept: "application/json",
      ...(typeof init.body === "string" ? { "Content-Type": "application/json" } : {}),
      Authorization: `Bearer ${accessToken}`,
    },
    cache: "no-store",
  });

  if (!response.ok) {
    throw new BackendError(
      response.status,
      await getErrorMessage(response, "No se pudo completar la operación. Intenta más tarde.", {
        forbidden: "No tienes permiso para gestionar los procesos de este despacho.",
        notFound: "No se encontró la medida o el proceso solicitado.",
        conflict: "La operación no se puede completar con el estado actual del proceso o de la medida.",
      }),
    );
  }

  return response;
}

/**
 * Obtiene los despachos y administradores de despacho del consejo del usuario, para registrar una medida.
 * @param accessToken Token de la sesión, enviado como Bearer.
 * @returns Las opciones del consejo del usuario.
 * @throws {BackendError} Si el backend responde con un error HTTP (401, 403, etc.).
 */
export async function listOpcionesMedidasInBackend(accessToken: string): Promise<OpcionesMedidas> {
  const response = await fetch(`${getApiUrl()}/medidas/opciones`, {
    headers: {
      Accept: "application/json",
      Authorization: `Bearer ${accessToken}`,
    },
    cache: "no-store",
  });

  if (!response.ok) {
    throw new BackendError(
      response.status,
      await getErrorMessage(
        response,
        "No se pudieron cargar las opciones de la medida. Intenta más tarde.",
        {
          forbidden: "No tienes permiso para registrar medidas.",
          notFound: "No se encontraron las opciones para registrar medidas. Verifica que el backend esté actualizado.",
        },
      ),
    );
  }

  return (await response.json()) as OpcionesMedidas;
}

/**
 * Registra una medida con sus archivos y distribuciones. Se envía como multipart/form-data.
 * @param accessToken Token de la sesión, enviado como Bearer.
 * @param formulario Campos y archivos de la medida, con los nombres que espera el backend.
 * @throws {BackendError} Si el backend rechaza los datos (400), la medida ya existe (409) u otro error HTTP.
 */
export async function createMedidaInBackend(accessToken: string, formulario: FormData): Promise<void> {
  const response = await fetch(`${getApiUrl()}/medidas`, {
    method: "POST",
    headers: {
      Accept: "application/json",
      Authorization: `Bearer ${accessToken}`,
    },
    body: formulario,
    cache: "no-store",
  });

  if (!response.ok) {
    throw new BackendError(
      response.status,
      await getErrorMessage(response, "No se pudo registrar la medida. Intenta más tarde.", {
        forbidden: "No tienes permiso para registrar medidas.",
      }),
    );
  }
}

/**
 * Solicita a los administradores del sistema crear o cambiar el Administrador del Despacho.
 * @param accessToken Token de la sesión, enviado como Bearer.
 * @param datos Despacho, tipo de solicitud y datos propuestos del nuevo administrador.
 * @throws {BackendError} Si el despacho no es válido, ya tiene administrador, la solicitud no aplica
 * o no se pudo enviar el correo.
 */
export async function solicitarAdministradorDespachoInBackend(
  accessToken: string,
  datos: SolicitudAdministradorRequest,
): Promise<void> {
  await requestMedidas(accessToken, "/solicitud-administrador-despacho", {
    method: "POST",
    body: JSON.stringify(datos),
  });
}

/** Obtiene el catálogo de consejos seccionales, incluidos los inactivos. */
export async function listConsejosSeccionalesInBackend(
  accessToken: string,
): Promise<ConsejoSeccional[]> {
  return requestMaestra<ConsejoSeccional[]>(accessToken, "/consejos-seccionales");
}

/** Obtiene el catálogo de departamentos activos. */
export async function listDepartamentosInBackend(accessToken: string): Promise<Departamento[]> {
  return requestMaestra<Departamento[]>(accessToken, "/departamentos");
}

/** Obtiene los municipios activos de un departamento. */
export async function listMunicipiosInBackend(
  accessToken: string,
  departamentoId: string,
): Promise<Municipio[]> {
  return requestMaestra<Municipio[]>(
    accessToken,
    `/municipios?departamentoId=${encodeURIComponent(departamentoId)}`,
  );
}

/** Obtiene el catálogo de jurisdicciones activas. */
export async function listJurisdiccionesInBackend(accessToken: string): Promise<Jurisdiccion[]> {
  return requestMaestra<Jurisdiccion[]>(accessToken, "/jurisdicciones");
}

/** Obtiene el catálogo de distritos activos. */
export async function listDistritosInBackend(accessToken: string): Promise<Distrito[]> {
  return requestMaestra<Distrito[]>(accessToken, "/distritos");
}

/** Obtiene el catálogo de circuitos activos. */
export async function listCircuitosInBackend(accessToken: string): Promise<Circuito[]> {
  return requestMaestra<Circuito[]>(accessToken, "/circuitos");
}

/** Obtiene el catálogo de especialidades activas. */
export async function listEspecialidadesInBackend(accessToken: string): Promise<Especialidad[]> {
  return requestMaestra<Especialidad[]>(accessToken, "/especialidades");
}

/** Obtiene el catálogo de sub especialidades activas. */
export async function listSubEspecialidadesInBackend(
  accessToken: string,
): Promise<SubEspecialidad[]> {
  return requestMaestra<SubEspecialidad[]>(accessToken, "/sub-especialidades");
}

/** Obtiene el catálogo de entidades activas. */
export async function listEntidadesInBackend(accessToken: string): Promise<Entidad[]> {
  return requestMaestra<Entidad[]>(accessToken, "/entidades");
}

/**
 * Resuelve la clasificación territorial general y específica de un despacho.
 * @param accessToken Token de la sesión, enviado como Bearer.
 * @param params Jurisdicción y municipio obligatorios; subespecialidad opcional.
 * @returns Las clasificaciones general y específica encontradas.
 * @throws {BackendError} Si el backend responde con un error HTTP.
 */
export async function resolverTerritorioInBackend(
  accessToken: string,
  params: { jurisdiccionId: string; municipioId: string; subEspecialidadId?: string | null },
): Promise<ResolverTerritorioResponse> {
  const query = new URLSearchParams({
    jurisdiccionId: params.jurisdiccionId,
    municipioId: params.municipioId,
  });
  if (params.subEspecialidadId) {
    query.set("subEspecialidadId", params.subEspecialidadId);
  }

  return requestMaestra<ResolverTerritorioResponse>(
    accessToken,
    `/despachos-clasificaciones/resolver-territorio?${query.toString()}`,
    "No se pudo consultar la clasificación territorial. Intenta más tarde.",
  );
}

/**
 * Envía una petición de lectura a los catálogos maestros.
 * @param accessToken Token de la sesión.
 * @param ruta Ruta dentro de /api/maestras (por ejemplo "/departamentos").
 * @param fallback Mensaje genérico para errores sin detalle del recurso.
 * @returns El catálogo deserializado.
 */
async function requestMaestra<T>(
  accessToken: string,
  ruta: string,
  fallback = "No se pudieron cargar los catálogos. Intenta más tarde.",
): Promise<T> {
  const response = await fetch(`${getApiUrl()}/maestras${ruta}`, {
    headers: {
      Accept: "application/json",
      Authorization: `Bearer ${accessToken}`,
    },
    cache: "no-store",
  });

  if (!response.ok) {
    throw new BackendError(
      response.status,
      await getErrorMessage(response, fallback, {
        forbidden: "No tienes permiso para consultar los catálogos.",
      }),
    );
  }

  return (await response.json()) as T;
}

/**
 * Envía una petición a los endpoints de usuarios y lanza `BackendError` si falla.
 * @param accessToken Token de la sesión.
 * @param subruta Sufijo de la ruta de usuarios (por ejemplo "/{id}").
 * @param init Opciones extra de la petición.
 * @returns La respuesta exitosa.
 */
async function requestUsuarios(
  accessToken: string,
  subruta: string,
  init: Pick<RequestInit, "method" | "body"> = {},
): Promise<Response> {
  const response = await fetch(`${getApiUrl()}/usuarios${subruta}`, {
    ...init,
    headers: {
      Accept: "application/json",
      ...(typeof init.body === "string" ? { "Content-Type": "application/json" } : {}),
      Authorization: `Bearer ${accessToken}`,
    },
    cache: "no-store",
  });

  if (!response.ok) {
    throw new BackendError(
      response.status,
      await getErrorMessage(response, "No se pudo completar la operación. Intenta más tarde."),
    );
  }

  return response;
}

/**
 * Obtiene el perfil del usuario de la sesión.
 * @param accessToken Token de la sesión, enviado como Bearer.
 * @returns Datos personales, correo y roles del usuario.
 * @throws {BackendError} Si el backend responde con un error HTTP (401, 404, etc.).
 */
export async function getPerfilInBackend(accessToken: string): Promise<Perfil> {
  const response = await requestPerfil(accessToken, "GET");
  return (await response.json()) as Perfil;
}

/**
 * Actualiza nombres y apellidos del usuario de la sesión. El correo y los roles no cambian.
 * @param accessToken Token de la sesión, enviado como Bearer.
 * @param datos Datos personales nuevos.
 * @returns El perfil actualizado.
 * @throws {BackendError} Si el backend responde con un error HTTP.
 */
export async function actualizarPerfilInBackend(
  accessToken: string,
  datos: ActualizarPerfilRequest,
): Promise<Perfil> {
  const response = await requestPerfil(accessToken, "PUT", datos);
  return (await response.json()) as Perfil;
}

/**
 * Cambia la contraseña del usuario de la sesión. La sesión actual sigue activa.
 * @param accessToken Token de la sesión, enviado como Bearer.
 * @param datos Contraseña actual y nueva.
 * @throws {BackendError} Si la contraseña actual no coincide (400) u otro error HTTP.
 */
export async function cambiarContrasenaInBackend(
  accessToken: string,
  datos: CambiarContrasenaRequest,
): Promise<void> {
  await requestPerfil(accessToken, "PUT", datos, "/contrasena");
}

/**
 * Envía una petición a los endpoints de perfil y lanza `BackendError` si la respuesta no es exitosa.
 * @param accessToken Token de la sesión.
 * @param method Método HTTP.
 * @param body Cuerpo JSON opcional.
 * @param subruta Sufijo de la ruta de perfil (por ejemplo "/contrasena").
 * @returns La respuesta exitosa.
 */
async function requestPerfil(
  accessToken: string,
  method: "GET" | "PUT",
  body?: unknown,
  subruta = "",
): Promise<Response> {
  const response = await fetch(`${getApiUrl()}/autenticacion/perfil${subruta}`, {
    method,
    headers: {
      Accept: "application/json",
      ...(body === undefined ? {} : { "Content-Type": "application/json" }),
      Authorization: `Bearer ${accessToken}`,
    },
    body: body === undefined ? undefined : JSON.stringify(body),
    cache: "no-store",
  });

  if (!response.ok) {
    throw new BackendError(response.status, await getPerfilErrorMessage(response));
  }
  return response;
}

/**
 * Obtiene el mensaje para el usuario de un error de perfil.
 * Si el backend envía `mensaje` (p. ej. contraseña actual incorrecta), se usa tal cual.
 */
async function getPerfilErrorMessage(response: Response): Promise<string> {
  if (response.status === 400) {
    const body = (await response.json().catch(() => null)) as { mensaje?: unknown } | null;
    if (typeof body?.mensaje === "string") {
      return body.mensaje;
    }
    return "Los datos ingresados no son válidos.";
  }
  if (response.status === 401) {
    return "Tu sesión expiró. Vuelve a iniciar sesión.";
  }
  if (response.status === 404) {
    return "No se encontró tu perfil. Contacta al administrador del sistema.";
  }
  return "No se pudo completar la operación. Intenta más tarde.";
}

/** Lee la URL base del backend desde el entorno y falla de forma explícita si no existe. */
function getApiUrl(): string {
  const apiUrl = process.env.API_URL;
  if (!apiUrl) {
    throw new Error("La variable de entorno API_URL no está configurada.");
  }
  return apiUrl;
}

/** Traduce el código HTTP de un error de login a un mensaje para el usuario. */
function getLoginErrorMessage(status: number): string {
  if (status === 400) {
    return "Los datos ingresados no son válidos.";
  }
  if (status === 401) {
    return "Correo o contraseña incorrectos.";
  }
  return "El servicio de autenticación no está disponible. Intenta más tarde.";
}

/** Mensajes alternativos para los códigos de error que dependen del recurso consultado. */
type ErrorMessages = {
  forbidden?: string;
  notFound?: string;
  conflict?: string;
};

/**
 * Obtiene el mensaje para el usuario de un error del backend.
 * Prioriza el `mensaje` enviado por la API y, si no existe, el primer error de validación.
 * @param response Respuesta no exitosa del backend.
 * @param fallback Mensaje genérico para errores sin detalle.
 * @param messages Mensajes propios del recurso para 403, 404 y 409.
 * @returns Mensaje en español apto para la interfaz.
 */
async function getErrorMessage(
  response: Response,
  fallback: string,
  messages: ErrorMessages = {},
): Promise<string> {
  if (response.status === 401) {
    return "Tu sesión expiró. Vuelve a iniciar sesión.";
  }

  const body = (await response.json().catch(() => null)) as {
    mensaje?: unknown;
    errors?: unknown;
  } | null;

  if (typeof body?.mensaje === "string" && body.mensaje.trim()) {
    return body.mensaje;
  }

  const validationError = getFirstValidationError(body?.errors);
  if (validationError) {
    return validationError;
  }

  if (response.status === 400) {
    return "Los datos ingresados no son válidos.";
  }
  if (response.status === 403) {
    return messages.forbidden ?? "No tienes permiso para administrar usuarios.";
  }
  if (response.status === 404) {
    return messages.notFound ?? "No se encontró el usuario solicitado.";
  }
  if (response.status === 409) {
    return (
      messages.conflict ?? "La operación no se puede completar con el estado actual del usuario."
    );
  }
  return fallback;
}

/** Extrae el primer mensaje de una colección de errores de validación de ASP.NET Core. */
function getFirstValidationError(errors: unknown): string | null {
  if (typeof errors !== "object" || errors === null) {
    return null;
  }

  for (const value of Object.values(errors)) {
    if (!Array.isArray(value)) {
      continue;
    }
    const message = value.find(
      (item): item is string => typeof item === "string" && item.trim().length > 0,
    );
    if (message) {
      return message;
    }
  }
  return null;
}
