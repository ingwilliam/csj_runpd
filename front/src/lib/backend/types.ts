/** Credenciales enviadas a POST /api/autenticacion/login (según OpenAPI del backend). */
export type LoginRequest = {
  correoElectronico: string;
  contrasena: string;
};

/** Respuesta 200 de POST /api/autenticacion/login. */
export type LoginResponse = {
  accessToken: string;
  tokenType: string;
  /** Fecha de expiración del token en formato ISO 8601 (UTC). */
  expiraUtc: string;
  /** Indica que el usuario entró con una contraseña temporal y debe cambiarla. */
  debeCambiarContrasena: boolean;
};

/** Cuerpo de POST /api/autenticacion/recuperar-contrasena. */
export type RecuperarContrasenaRequest = {
  correoElectronico: string;
};

/** Rol asignado a un usuario, tal como lo devuelve GET /api/usuarios. */
export type RolAsignado = {
  id: string;
  nombre: string;
};

/** Perfil del usuario autenticado, devuelto por GET /api/autenticacion/perfil. */
export type Perfil = {
  id: string;
  primerNombre: string;
  segundoNombre: string | null;
  primerApellido: string;
  segundoApellido: string | null;
  correoElectronico: string;
  roles: string[];
  consejoSeccionalId: string | null;
  consejoSeccionalNombre: string | null;
  despachoId: string | null;
  despachoNombre: string | null;
};

/** Datos personales editables en PUT /api/autenticacion/perfil. */
export type ActualizarPerfilRequest = {
  primerNombre: string;
  segundoNombre: string | null;
  primerApellido: string;
  segundoApellido: string | null;
};

/** Cuerpo de PUT /api/autenticacion/perfil/contrasena. */
export type CambiarContrasenaRequest = {
  contrasenaActual: string;
  contrasenaNueva: string;
};

/** Rol del catálogo devuelto por GET /api/roles. */
export type Rol = {
  id: string;
  nombre: string;
  descripcion: string | null;
  activo: boolean;
  /** Fecha de creación en formato ISO 8601 (UTC). */
  fechaCreacionUtc: string;
};

/** Datos personales y correo editables de un usuario. */
export type UsuarioDatos = {
  primerNombre: string;
  segundoNombre: string | null;
  primerApellido: string;
  segundoApellido: string | null;
  correoElectronico: string;
};

/** Cuerpo de POST /api/usuarios. Los roles son opcionales. */
export type CrearUsuarioRequest = UsuarioDatos & {
  contrasena: string;
  roles?: string[];
  /** Obligatorio si se asigna el rol de Administrador del Consejo Seccional o del Despacho. */
  consejoSeccionalId?: string | null;
  /** Obligatorio solo si se asigna el rol de Administrador del Despacho. */
  despachoId?: string | null;
};

/** Cuerpo de PUT /api/usuarios/{id}. Si se envían roles, reemplazan los actuales. */
export type ActualizarUsuarioRequest = UsuarioDatos & {
  roles?: string[];
  /** Valor final del consejo: el backend lo borra si no se envía con un rol que lo exija. */
  consejoSeccionalId?: string | null;
  /** Valor final del despacho: el backend lo borra si no se envía con el rol de despacho. */
  despachoId?: string | null;
};

/** Cuerpo de PUT /api/usuarios/{id}/roles. */
export type ActualizarRolesRequest = {
  roles: string[];
  /** Consejo final; si se omite, se conserva el actual. */
  consejoSeccionalId?: string | null;
  /** Despacho final; si se omite, se conserva el actual. */
  despachoId?: string | null;
};

/** Estado por el que se puede filtrar el listado de usuarios. */
export type EstadoFiltroUsuarios = "todos" | "activos" | "inactivos";

/** Parámetros de consulta de GET /api/usuarios. */
export type ListarUsuariosParams = {
  pagina?: number;
  tamano?: number;
  busqueda?: string;
  estado?: EstadoFiltroUsuarios;
};

/** Usuario dentro de `items` en la respuesta de GET /api/usuarios. */
export type Usuario = {
  id: string;
  primerNombre: string;
  segundoNombre: string | null;
  primerApellido: string;
  segundoApellido: string | null;
  correoElectronico: string;
  activo: boolean;
  /** Fecha de creación en formato ISO 8601 (UTC). */
  fechaCreacionUtc: string;
  roles: RolAsignado[];
  consejoSeccionalId: string | null;
  consejoSeccionalNombre: string | null;
  despachoId: string | null;
  despachoNombre: string | null;
};

/** Despacho seleccionable al registrar una medida (GET /api/medidas/opciones). */
export type OpcionDespachoMedida = {
  id: string;
  codigo: string;
  nombre: string;
  /** Indica si el despacho tiene un administrador activo asignado. */
  tieneAdministrador: boolean;
  /** Usuario asignado al despacho, activo o inactivo. */
  administrador: OpcionAdministradorDespacho | null;
};

/** Usuario asignado como administrador de un despacho. */
export type OpcionAdministradorDespacho = {
  id: string;
  primerNombre: string;
  segundoNombre: string | null;
  primerApellido: string;
  segundoApellido: string | null;
  correoElectronico: string;
  activo: boolean;
};

/** Despacho seleccionable en un formulario (GET /api/despachos/opciones). */
export type DespachoOpcion = {
  id: string;
  codigo: string;
  nombre: string;
};

/** Respuesta de GET /api/medidas/opciones: despachos del consejo del usuario autenticado. */
export type OpcionesMedidas = {
  despachos: OpcionDespachoMedida[];
};

/** Tipo de solicitud de administrador de despacho. */
export type TipoSolicitudAdministrador = "Creacion" | "Cambio";

/** Datos propuestos para el nuevo administrador de un despacho. */
export type NuevoAdministradorSolicitud = {
  primerNombre: string;
  segundoNombre: string | null;
  primerApellido: string;
  segundoApellido: string | null;
  correoElectronico: string;
};

/** Cuerpo de POST /api/medidas/solicitud-administrador-despacho. */
export type SolicitudAdministradorRequest = {
  despachoId: string;
  tipo: TipoSolicitudAdministrador;
  nuevoAdministrador: NuevoAdministradorSolicitud;
};

/** Estado de una medida de descongestión. */
export type EstadoMedida = "Creada" | "Notificada" | "Inactiva";

/** Medida del listado GET /api/medidas. */
export type MedidaResumen = {
  id: string;
  consejoSeccionalNombre: string;
  acuerdoNumero: string;
  acuerdoAnio: number;
  fechaInicio: string;
  fechaFin: string;
  descripcion: string | null;
  resolucionNumero: string | null;
  resolucionAnio: number | null;
  totalDistribuciones: number;
  /** Fecha de registro en formato ISO 8601 (UTC). */
  fechaRegistroUtc: string;
  estado: EstadoMedida;
  /** Indica si la medida está activa. */
  activo: boolean;
};

/** Filtros disponibles para el listado de medidas según su estado. */
export type EstadoFiltroMedidas = "todos" | "creadas" | "notificadas" | "inactivas";

/** Parámetros de consulta de GET /api/medidas. */
export type ListarMedidasParams = {
  pagina?: number;
  tamano?: number;
  busqueda?: string;
  estado?: EstadoFiltroMedidas;
};

/** Página de medidas devuelta por GET /api/medidas. */
export type MedidasPaginadas = {
  items: MedidaResumen[];
  pagina: number;
  tamano: number;
  /** Medidas que cumplen la búsqueda y el estado. */
  total: number;
  totalPaginas: number;
  /** Total de medidas, sin búsqueda ni estado. */
  totalMedidas: number;
  /** Total de medidas creadas, sin búsqueda. */
  totalCreadas: number;
  /** Total de medidas notificadas, sin búsqueda. */
  totalNotificadas: number;
  /** Total de medidas activas, sin búsqueda. */
  totalActivas: number;
  /** Total de medidas inactivas, sin búsqueda. */
  totalInactivas: number;
};

/** Traslado de procesos dentro del detalle de una medida. */
export type DistribucionMedida = {
  despachoOrigenId: string;
  despachoOrigenCodigo: string;
  despachoOrigenNombre: string;
  despachoDestinoId: string;
  despachoDestinoCodigo: string;
  despachoDestinoNombre: string;
  procesosAutorizados: number;
};

/** Administrador asignado a un despacho dentro del detalle de una medida. */
export type AdministradorMedida = {
  despachoId: string;
  despachoCodigo: string;
  despachoNombre: string;
  primerNombre: string;
  segundoNombre: string | null;
  primerApellido: string;
  segundoApellido: string | null;
  correoElectronico: string;
  usuarioId: string;
  activo: boolean;
};

/** Detalle de una medida: GET /api/medidas/{id}. */
export type MedidaDetalle = {
  id: string;
  consejoSeccionalId: string;
  consejoSeccionalNombre: string;
  acuerdoNumero: string;
  acuerdoAnio: number;
  acuerdoArchivo: string;
  fechaInicio: string;
  fechaFin: string;
  descripcion: string | null;
  resolucionNumero: string | null;
  resolucionAnio: number | null;
  resolucionArchivo: string | null;
  fechaRegistroUtc: string;
  estado: EstadoMedida;
  /** Indica si la medida está activa. */
  activo: boolean;
  distribuciones: DistribucionMedida[];
  administradores: AdministradorMedida[];
};

/** Consejo seccional del catálogo GET /api/maestras/consejos-seccionales. */
export type ConsejoSeccional = {
  id: string;
  nombre: string;
  activo: boolean;
  /** Fecha de creación en formato ISO 8601 (UTC). */
  fechaCreacionUtc: string;
};

/** Página de usuarios devuelta por GET /api/usuarios. */
export type UsuariosPaginados = {
  items: Usuario[];
  pagina: number;
  tamano: number;
  /** Usuarios que cumplen la búsqueda y el filtro. */
  total: number;
  totalPaginas: number;
  /** Total de usuarios registrados, sin filtros. */
  totalUsuarios: number;
  /** Total de usuarios activos, sin filtros. */
  totalActivos: number;
  /** Total de usuarios inactivos, sin filtros. */
  totalInactivos: number;
};

/** Estado funcional de un despacho, tal como lo exige el backend. */
export type EstadoDespacho = "CREADO" | "MODIFICADO" | "TRASLADADO" | "SUPRIMIDO";

/** Estado por el que se puede filtrar el listado de despachos.
 * Cada categoría es mutuamente excluyente: un despacho suprimido no se cuenta
 * ni en Permanentes ni en De Descongestión.
 */
export type EstadoFiltroDespachos = "todos" | "permanentes" | "descongestion" | "suprimidos";

/** Parámetros de consulta de GET /api/despachos. */
export type ListarDespachosParams = {
  pagina?: number;
  tamano?: number;
  busqueda?: string;
  estado?: EstadoFiltroDespachos;
};

/** Datos editables de un despacho, usados al crear y al actualizar. */
export type DespachoDatos = {
  codigo: string;
  nombre: string;
  estado: EstadoDespacho;
  promiscuo: boolean;
  esDescongestion: boolean;
  direccion: string | null;
  complementoDireccion: string | null;
  telefonoFijo: string | null;
  telefonoCelular: string | null;
  correo: string | null;
  horarioAtencion: string | null;
  especialidadId: string | null;
  subEspecialidadId: string | null;
  municipioId: string;
  jurisdiccionId: string;
  distritoId: string | null;
  circuitoId: string | null;
  distritoSubEspecialidadId: string | null;
  circuitoSubEspecialidadId: string | null;
  entidadId: string | null;
};

/** Cuerpo de POST /api/despachos. */
export type CrearDespachoRequest = DespachoDatos;

/** Cuerpo de PUT /api/despachos/{id}. */
export type ActualizarDespachoRequest = DespachoDatos;

/** Despacho devuelto por GET /api/despachos. */
export type Despacho = DespachoDatos & {
  id: string;
  activo: boolean;
  /** Fecha de creación en formato ISO 8601 (UTC). */
  fechaCreacionUtc: string;
};

/** Página de despachos devuelta por GET /api/despachos. */
export type DespachosPaginados = {
  items: Despacho[];
  pagina: number;
  tamano: number;
  /** Despachos que cumplen la búsqueda y el filtro. */
  total: number;
  totalPaginas: number;
  /** Total de despachos, sin filtros. */
  totalDespachos: number;
  /** Total de despachos activos y no de descongestión (permanentes), sin filtros. */
  totalPermanentes: number;
  /** Total de despachos activos y de descongestión, sin filtros. */
  totalDescongestion: number;
  /** Total de despachos inactivos (suprimidos), sin filtros. */
  totalSuprimidos: number;
};

/** Departamento del catálogo GET /api/maestras/departamentos. */
export type Departamento = {
  id: string;
  nombre: string;
  codigoDivpola: string;
  activo: boolean;
  fechaCreacionUtc: string;
};

/** Municipio del catálogo GET /api/maestras/municipios. */
export type Municipio = {
  id: string;
  nombre: string;
  tipo: string | null;
  pdet: boolean;
  codigoDivpola: string;
  departamentoId: string;
  consejoSeccionalId: string | null;
  direccionSeccionalId: string | null;
  activo: boolean;
  fechaCreacionUtc: string;
};

/** Jurisdicción del catálogo GET /api/maestras/jurisdicciones. */
export type Jurisdiccion = {
  id: string;
  nombre: string;
  funcion: boolean;
  activo: boolean;
  fechaCreacionUtc: string;
};

/** Distrito del catálogo GET /api/maestras/distritos. */
export type Distrito = {
  id: string;
  nombre: string;
  jurisdiccionId: string;
  subEspecialidadId: string | null;
  activo: boolean;
  fechaCreacionUtc: string;
};

/** Circuito del catálogo GET /api/maestras/circuitos. */
export type Circuito = {
  id: string;
  nombre: string;
  distritoId: string;
  subEspecialidadId: string | null;
  activo: boolean;
  fechaCreacionUtc: string;
};

/** Especialidad del catálogo GET /api/maestras/especialidades. */
export type Especialidad = {
  id: string;
  nombre: string;
  descripcion: string | null;
  activo: boolean;
  fechaCreacionUtc: string;
};

/** Sub especialidad del catálogo GET /api/maestras/sub-especialidades. */
export type SubEspecialidad = {
  id: string;
  especialidadId: string | null;
  nombre: string;
  descripcion: string | null;
  promiscuo: boolean;
  codigo: string | null;
  activo: boolean;
  fechaCreacionUtc: string;
};

/** Entidad del catálogo GET /api/maestras/entidades. */
export type Entidad = {
  id: string;
  codigo: string;
  nombre: string;
  jurisdiccionId: string;
  activo: boolean;
  fechaCreacionUtc: string;
};

/**
 * Clasificación territorial de un despacho.
 * Devuelta por GET /api/maestras/despachos-clasificaciones/resolver-territorio.
 */
export type DespachoClasificacion = {
  id: string;
  jurisdiccionId: string;
  municipioId: string;
  subEspecialidadId: string | null;
  distritoId: string;
  circuitoId: string | null;
  activo: boolean;
  fechaCreacionUtc: string;
};

/** Respuesta de resolver la clasificación territorial general y específica. */
export type ResolverTerritorioResponse = {
  general: DespachoClasificacion | null;
  especifico: DespachoClasificacion | null;
};

/** Catálogos maestros que alimentan el formulario y el detalle de despachos. */
export type CatalogosDespachos = {
  departamentos: Departamento[];
  jurisdicciones: Jurisdiccion[];
  distritos: Distrito[];
  circuitos: Circuito[];
  especialidades: Especialidad[];
  subEspecialidades: SubEspecialidad[];
  entidades: Entidad[];
};

/** Estado de envío de un proceso dentro de la medida. */
export type EstadoEnvioProceso = "Pendiente" | "Enviado";

/** Tipo de persona de una parte del proceso. */
export type TipoPersonaProceso = "Natural" | "Juridica";

/** Rol de una parte dentro del proceso. */
export type RolParteProceso = "Demandante" | "Demandado";

/** Despacho origen o destino dentro del módulo de procesos. */
export type DespachoProceso = {
  id: string;
  codigo: string;
  nombre: string;
  esDescongestion: boolean;
  estado: string;
  promiscuo: boolean;
  direccion: string | null;
  correo: string | null;
  municipioId: string;
  municipioNombre: string;
  jurisdiccionId: string;
  jurisdiccionNombre: string;
  distritoId: string | null;
  distritoNombre: string | null;
  circuitoId: string | null;
  circuitoNombre: string | null;
  especialidadId: string | null;
  especialidadNombre: string | null;
  subEspecialidadId: string | null;
  subEspecialidadNombre: string | null;
};

/** Administrador asignado a un despacho dentro de una medida. */
export type AdministradorProceso = {
  usuarioId: string;
  nombreCompleto: string;
  correoElectronico: string;
  activo: boolean;
};

/** Distribución origen-destino con sus cupos y administrador. */
export type DestinoDistribucionProceso = {
  distribucionId: string;
  despachoId: string;
  codigo: string;
  nombre: string;
  procesosAutorizados: number;
  procesosRegistrados: number;
  procesosPendientes: number;
  procesosEnviados: number;
  administrador: AdministradorProceso | null;
};

/** Medida en la que el usuario administra un despacho origen. */
export type MedidaOrigen = {
  medidaId: string;
  despachoOrigenId: string;
  consejoSeccionalId: string;
  consejoSeccionalNombre: string;
  acuerdoNumero: string;
  acuerdoAnio: number;
  resolucionNumero: string | null;
  resolucionAnio: number | null;
  fechaInicio: string;
  fechaFin: string;
  descripcion: string | null;
  estado: string;
  activo: boolean;
  fechaRegistroUtc: string;
  despachoOrigen: DespachoProceso;
  destinos: DestinoDistribucionProceso[];
  procesosAutorizados: number;
  procesosRegistrados: number;
  procesosPendientes: number;
  procesosEnviados: number;
  cupoDisponible: number;
};

/** Parte (demandante o demandado) de un proceso. */
export type ParteProceso = {
  id: string;
  rol: RolParteProceso;
  tipoPersona: TipoPersonaProceso;
  primerNombre: string | null;
  segundoNombre: string | null;
  primerApellido: string | null;
  segundoApellido: string | null;
  razonSocial: string | null;
  nombreCompleto: string;
  correoElectronico: string;
};

/** Proceso registrado por el despacho origen. */
export type Proceso = {
  id: string;
  medidaId: string;
  distribucionId: string;
  despachoDestinoId: string;
  despachoDestinoCodigo: string;
  despachoDestinoNombre: string;
  codigo: string;
  estadoProceso: string;
  fechaUltimaActuacion: string;
  linkProceso: string | null;
  observaciones: string | null;
  estadoEnvio: EstadoEnvioProceso;
  fechaEnvioUtc: string | null;
  notaEnvio: string | null;
  demandantes: ParteProceso[];
  demandados: ParteProceso[];
};

/** Página de procesos de una medida. */
export type ProcesosPaginados = {
  medida: MedidaOrigen;
  items: Proceso[];
  pagina: number;
  tamano: number;
  total: number;
  totalPaginas: number;
};

/** Catálogos fijos del formulario de procesos. */
export type CatalogosProcesos = {
  estadosProceso: string[];
  tiposPersona: TipoPersonaProceso[];
  rolesParte: RolParteProceso[];
};

/** Parte enviada al registrar o editar un proceso. */
export type ParteProcesoRequest = {
  tipoPersona: TipoPersonaProceso;
  primerNombre: string | null;
  segundoNombre: string | null;
  primerApellido: string | null;
  segundoApellido: string | null;
  razonSocial: string | null;
  correoElectronico: string;
};

/** Datos editables de un proceso. */
export type ProcesoDatosRequest = {
  codigo: string;
  estadoProceso: string;
  fechaUltimaActuacion: string;
  linkProceso: string | null;
  observaciones: string | null;
  demandantes: ParteProcesoRequest[];
  demandados: ParteProcesoRequest[];
};

/** Cuerpo de POST /api/procesos/medidas/{medidaId}/despachos/{despachoOrigenId}/procesos. */
export type CrearProcesoRequest = ProcesoDatosRequest & {
  distribucionId: string;
};

/** Cuerpo de PUT /api/procesos/{id}. */
export type ActualizarProcesoRequest = ProcesoDatosRequest;

/** Cuerpo de POST /api/procesos/medidas/{medidaId}/despachos/{despachoOrigenId}/envios. */
export type EnvioProcesosRequest = {
  distribucionId: string;
  procesoIds: string[];
  nota: string | null;
};

/** Resultado de enviar procesos al despacho destino. */
export type EnvioProcesosResponse = {
  enviados: number;
  destinatarioNombre: string;
  destinatarioCorreo: string;
  copias: string[];
  fechaEnvioUtc: string;
};

/** Parámetros de consulta del listado de procesos. */
export type ListarProcesosParams = {
  pagina?: number;
  tamano?: number;
  busqueda?: string;
};
