using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Runpd.Api.Features.Medidas.Contracts;
using Runpd.Api.Features.Roles;

namespace Runpd.Api.Features.Medidas;

/// <summary>
/// Expone los endpoints HTTP para administrar medidas de descongestión.
/// Solo el Administrador del Consejo Seccional puede registrar medidas.
/// </summary>
[ApiController]
[Route("api/medidas")]
public sealed class MedidasController : ControllerBase
{
    private const string RolesLectura = RolesConocidos.AdministradorConsejoSeccional
        + "," + RolesConocidos.AdministradorDelSistema;

    private readonly MedidasService _servicio;

    /// <summary>
    /// Inicializa el controlador de medidas.
    /// </summary>
    /// <param name="servicio">Servicio que ejecuta las operaciones de medidas.</param>
    public MedidasController(MedidasService servicio)
    {
        _servicio = servicio;
    }

    /// <summary>
    /// Lista los despachos activos que pueden usarse al registrar una medida.
    /// </summary>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    /// <returns>Las opciones del consejo del usuario, 401 si el token no es válido o 403 si no tiene consejo.</returns>
    [HttpGet("opciones")]
    [Authorize(Roles = RolesConocidos.AdministradorConsejoSeccional)]
    [ProducesResponseType(typeof(OpcionesMedidaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<OpcionesMedidaResponse>> ObtenerOpciones(CancellationToken tokenCancelacion)
    {
        if (!TryObtenerUsuarioId(out var usuarioId))
        {
            return Unauthorized();
        }

        var opciones = await _servicio.ObtenerOpcionesAsync(usuarioId, tokenCancelacion);
        if (opciones is null)
        {
            return StatusCode(
                StatusCodes.Status403Forbidden,
                new { mensaje = "El usuario no existe, está inactivo o no tiene un consejo seccional asignado." });
        }

        return Ok(opciones);
    }

    /// <summary>
    /// Registra una medida de descongestión con sus archivos y distribuciones.
    /// </summary>
    /// <param name="solicitud">Datos de la medida enviados como <c>multipart/form-data</c>.</param>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    /// <returns>La medida creada (201), o 400, 401, 403 y 409 según el motivo del rechazo.</returns>
    [HttpPost]
    [Authorize(Roles = RolesConocidos.AdministradorConsejoSeccional)]
    [ProducesResponseType(typeof(MedidaResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<MedidaResponse>> Crear(
        [FromForm] MedidaRequest solicitud,
        CancellationToken tokenCancelacion)
    {
        if (!TryObtenerUsuarioId(out var usuarioId))
        {
            return Unauthorized();
        }

        var resultado = await _servicio.CrearAsync(usuarioId, solicitud, tokenCancelacion);

        return resultado.Estado switch
        {
            EstadoOperacionMedida.Ok => StatusCode(
                StatusCodes.Status201Created,
                ConvertirRespuesta(resultado.Medida!)),
            EstadoOperacionMedida.UsuarioNoEncontrado => Unauthorized(
                new { mensaje = "El usuario autenticado no existe o está inactivo." }),
            EstadoOperacionMedida.UsuarioSinConsejo => StatusCode(
                StatusCodes.Status403Forbidden,
                new { mensaje = "El usuario no tiene un consejo seccional asignado." }),
            EstadoOperacionMedida.FechasInvalidas => BadRequest(
                new { mensaje = "La fecha de fin debe ser posterior a la fecha de inicio." }),
            EstadoOperacionMedida.DistribucionInvalida => BadRequest(
                new { mensaje = "El despacho origen y el destino de una distribución deben ser distintos." }),
            EstadoOperacionMedida.ArchivoInvalido => BadRequest(
                new { mensaje = "El acuerdo es obligatorio. Los archivos deben ser PDF, Word o Excel de máximo 15 MB." }),
            EstadoOperacionMedida.RelacionInvalida => BadRequest(
                new { mensaje = "Uno o más despachos no existen o están inactivos." }),
            EstadoOperacionMedida.AcuerdoDuplicado => Conflict(
                new { mensaje = "Ya existe una medida con ese número y año de acuerdo en el consejo seccional." }),
            EstadoOperacionMedida.DespachoSinAdministrador => BadRequest(
                new { mensaje = "Todos los despachos de la distribución deben tener un administrador activo asignado." }),
            EstadoOperacionMedida.RegistroDuplicado => Conflict(
                new { mensaje = "Hay una distribución repetida en la medida." }),
            _ => throw new InvalidOperationException(
                $"Estado de creación de medida no controlado: {resultado.Estado}.")
        };
    }

    /// <summary>
    /// Lista las medidas paginadas. El Administrador del Consejo Seccional ve las de su consejo;
    /// el Administrador del sistema ve las de todos los consejos.
    /// </summary>
    /// <param name="consulta">Página, tamaño y búsqueda por número de acuerdo.</param>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    /// <returns>La página de medidas, 401 si el token no es válido o 403 si el consejo no está asignado.</returns>
    [HttpGet]
    [Authorize(Roles = RolesLectura)]
    [ProducesResponseType(typeof(MedidasPaginadasResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<MedidasPaginadasResponse>> Listar(
        [FromQuery] ListarMedidasQuery consulta,
        CancellationToken tokenCancelacion)
    {
        if (!TryObtenerUsuarioId(out var usuarioId))
        {
            return Unauthorized();
        }

        var resultado = await _servicio.ObtenerPaginadasAsync(
            usuarioId,
            VerTodosLosConsejos(),
            consulta,
            tokenCancelacion);

        if (resultado is null)
        {
            return SinConsejo();
        }

        return Ok(resultado);
    }

    /// <summary>
    /// Obtiene el detalle de una medida con sus distribuciones y administradores.
    /// </summary>
    /// <param name="id">Identificador de la medida.</param>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    /// <returns>El detalle, o 404 si no existe o no pertenece al consejo del usuario.</returns>
    [HttpGet("{id:guid}")]
    [Authorize(Roles = RolesLectura)]
    [ProducesResponseType(typeof(MedidaDetalleResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MedidaDetalleResponse>> ObtenerPorId(Guid id, CancellationToken tokenCancelacion)
    {
        if (!TryObtenerUsuarioId(out var usuarioId))
        {
            return Unauthorized();
        }

        var detalle = await _servicio.ObtenerDetalleAsync(usuarioId, VerTodosLosConsejos(), id, tokenCancelacion);
        if (detalle is null)
        {
            return NotFound(new { mensaje = "No se encontró la medida solicitada." });
        }

        return Ok(detalle);
    }

    /// <summary>
    /// Actualiza una medida del consejo del usuario con los datos, archivos opcionales
    /// y distribuciones enviados como <c>multipart/form-data</c>.
    /// </summary>
    /// <param name="id">Identificador de la medida.</param>
    /// <param name="solicitud">Nuevos datos, archivos opcionales y distribuciones.</param>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    /// <returns>La medida actualizada, o 400, 404, 409 según el motivo del rechazo.</returns>
    [HttpPut("{id:guid}")]
    [Authorize(Roles = RolesConocidos.AdministradorConsejoSeccional)]
    [ProducesResponseType(typeof(MedidaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<MedidaResponse>> Actualizar(
        Guid id,
        [FromForm] ActualizarMedidaRequest solicitud,
        CancellationToken tokenCancelacion)
    {
        if (!TryObtenerUsuarioId(out var usuarioId))
        {
            return Unauthorized();
        }

        var resultado = await _servicio.ActualizarAsync(usuarioId, id, solicitud, tokenCancelacion);

        return resultado.Estado switch
        {
            EstadoOperacionMedida.Ok => Ok(ConvertirRespuesta(resultado.Medida!)),
            EstadoOperacionMedida.UsuarioSinConsejo => SinConsejo(),
            EstadoOperacionMedida.NoEncontrada => NotFound(new { mensaje = "No se encontró la medida solicitada." }),
            EstadoOperacionMedida.MedidaAnulada => Conflict(new { mensaje = "La medida está anulada y no se puede modificar." }),
            EstadoOperacionMedida.FechasInvalidas => BadRequest(
                new { mensaje = "La fecha de fin debe ser posterior a la fecha de inicio." }),
            EstadoOperacionMedida.DistribucionInvalida => BadRequest(
                new { mensaje = "El despacho origen y el destino de una distribución deben ser distintos." }),
            EstadoOperacionMedida.ArchivoInvalido => BadRequest(
                new { mensaje = "Los archivos deben ser PDF, Word o Excel de máximo 15 MB." }),
            EstadoOperacionMedida.RelacionInvalida => BadRequest(
                new { mensaje = "Uno o más despachos no existen o están inactivos." }),
            EstadoOperacionMedida.DespachoSinAdministrador => BadRequest(
                new { mensaje = "Todos los despachos de la distribución deben tener un administrador activo asignado." }),
            EstadoOperacionMedida.RegistroDuplicado => Conflict(
                new { mensaje = "Hay una distribución repetida en la medida." }),
            EstadoOperacionMedida.AcuerdoDuplicado => Conflict(
                new { mensaje = "Ya existe una medida con ese número y año de acuerdo en el consejo seccional." }),
            EstadoOperacionMedida.MedidaConProcesos => Conflict(
                new { mensaje = "La medida tiene procesos registrados. No se puede cambiar su distribución." }),
            _ => throw new InvalidOperationException(
                $"Estado de actualización de medida no controlado: {resultado.Estado}.")
        };
    }

    /// <summary>
    /// Descarga el archivo del acuerdo o de la resolución de una medida.
    /// </summary>
    /// <param name="id">Identificador de la medida.</param>
    /// <param name="tipo">Tipo de archivo: <c>acuerdo</c> o <c>resolucion</c>.</param>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    /// <returns>El archivo, 401, 404 si no existe o no pertenece al consejo del usuario.</returns>
    [HttpGet("{id:guid}/archivos/{tipo}")]
    [Authorize(Roles = RolesLectura)]
    [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DescargarArchivo(
        Guid id,
        string tipo,
        CancellationToken tokenCancelacion)
    {
        if (!TryObtenerUsuarioId(out var usuarioId))
        {
            return Unauthorized();
        }

        var archivo = await _servicio.ObtenerArchivoAsync(
            usuarioId,
            VerTodosLosConsejos(),
            id,
            tipo,
            tokenCancelacion);

        if (archivo is null)
        {
            return NotFound(new { mensaje = "No se encontró el archivo solicitado." });
        }

        return PhysicalFile(
            archivo.RutaCompleta,
            archivo.TipoContenido,
            archivo.NombreDescarga,
            enableRangeProcessing: true);
    }

    /// <summary>
    /// Activa o inactiva una medida del consejo del usuario sin eliminar su registro.
    /// </summary>
    /// <param name="id">Identificador de la medida.</param>
    /// <param name="activo">Nuevo estado activo: <see langword="true"/> para activar, <see langword="false"/> para inactivar.</param>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    /// <returns>La medida actualizada, o 404 o 409 según el motivo del rechazo.</returns>
    [HttpPatch("{id:guid}/activo/{activo:bool}")]
    [Authorize(Roles = RolesConocidos.AdministradorConsejoSeccional)]
    [ProducesResponseType(typeof(MedidaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<MedidaResponse>> CambiarActivo(Guid id, bool activo, CancellationToken tokenCancelacion)
    {
        if (!TryObtenerUsuarioId(out var usuarioId))
        {
            return Unauthorized();
        }

        var resultado = await _servicio.CambiarActivoAsync(usuarioId, id, activo, tokenCancelacion);

        return resultado.Estado switch
        {
            EstadoOperacionMedida.Ok => Ok(ConvertirRespuesta(resultado.Medida!)),
            EstadoOperacionMedida.UsuarioSinConsejo => SinConsejo(),
            EstadoOperacionMedida.NoEncontrada => NotFound(new { mensaje = "No se encontró la medida solicitada." }),
            _ => throw new InvalidOperationException(
                $"Estado de cambio de activo de medida no controlado: {resultado.Estado}.")
        };
    }

    /// <summary>
    /// Notifica una medida de descongestión enviando un correo a cada despacho involucrado.
    /// Solo se puede notificar una medida en estado "Creada".
    /// </summary>
    /// <param name="id">Identificador de la medida.</param>
    /// <param name="solicitud">Indica si es un reenvío.</param>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    /// <returns>200 si se notificó correctamente, 400 si la medida no está en estado "Creada", 404 si no existe.</returns>
    [HttpPost("{id:guid}/notificar")]
    [Authorize(Roles = RolesConocidos.AdministradorConsejoSeccional)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Notificar(
        Guid id,
        [FromBody] NotificarMedidaRequest solicitud,
        CancellationToken tokenCancelacion)
    {
        if (!TryObtenerUsuarioId(out var usuarioId))
        {
            return Unauthorized();
        }

        var resultado = await _servicio.NotificarAsync(usuarioId, id, solicitud.Reenvio, tokenCancelacion);

        return resultado.Estado switch
        {
            EstadoOperacionMedida.Ok => Ok(new { mensaje = "La medida se notificó correctamente." }),
            EstadoOperacionMedida.UsuarioSinConsejo => SinConsejo(),
            EstadoOperacionMedida.NoEncontrada => NotFound(new { mensaje = "No se encontró la medida solicitada." }),
            EstadoOperacionMedida.MedidaNotificada => Conflict(new { mensaje = "La medida ya fue notificada y no se puede notificar nuevamente." }),
            EstadoOperacionMedida.AdministradorNoDisponible => Conflict(
                new { mensaje = "No se puede notificar: uno o más despachos no tienen un administrador activo con correo." }),
            _ => throw new InvalidOperationException(
                $"Estado de notificación de medida no controlado: {resultado.Estado}.")
        };
    }

    /// <summary>
    /// Solicita a los administradores del sistema la creación o el cambio de un Administrador del Despacho
    /// para un despacho del consejo seccional del usuario autenticado.
    /// </summary>
    /// <param name="solicitud">Despacho, tipo de solicitud y datos propuestos del nuevo administrador.</param>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    /// <returns>200 si el correo se envió, 400 si los datos no son válidos, 403 si el despacho es de otro consejo,
    /// 404 si no existe, 409 si la solicitud no aplica o no hay administradores del sistema.</returns>
    [HttpPost("solicitud-administrador-despacho")]
    [Authorize(Roles = RolesConocidos.AdministradorConsejoSeccional)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> SolicitarAdministradorDespacho(
        [FromBody] SolicitudAdministradorDespachoRequest solicitud,
        CancellationToken tokenCancelacion)
    {
        if (!TryObtenerUsuarioId(out var usuarioId))
        {
            return Unauthorized();
        }

        var resultado = await _servicio.SolicitarAdministradorDespachoAsync(
            usuarioId,
            solicitud,
            tokenCancelacion);

        return resultado.Estado switch
        {
            EstadoSolicitudAdministrador.Ok => Ok(
                new { mensaje = "La solicitud se envió a los administradores del sistema." }),
            EstadoSolicitudAdministrador.UsuarioSinConsejo => SinConsejo(),
            EstadoSolicitudAdministrador.DespachoNoEncontrado => NotFound(
                new { mensaje = "No se encontró el despacho solicitado." }),
            EstadoSolicitudAdministrador.DatosInvalidos => BadRequest(
                new { mensaje = "Los datos del nuevo administrador no son válidos." }),
            EstadoSolicitudAdministrador.DespachoFueraDelConsejo => StatusCode(
                StatusCodes.Status403Forbidden,
                new { mensaje = "El despacho no pertenece al consejo seccional del usuario." }),
            EstadoSolicitudAdministrador.DespachoConAdministrador => Conflict(
                new { mensaje = "El despacho ya tiene un administrador activo asignado." }),
            EstadoSolicitudAdministrador.SinAdministradorActual => Conflict(
                new { mensaje = "El despacho no tiene un administrador asignado para cambiar." }),
            EstadoSolicitudAdministrador.SinCambios => Conflict(
                new { mensaje = "El nuevo administrador debe ser diferente al actual." }),
            EstadoSolicitudAdministrador.SinAdministradoresDelSistema => Conflict(
                new { mensaje = "No hay administradores del sistema activos para recibir la solicitud." }),
            EstadoSolicitudAdministrador.ErrorEnvioCorreo => StatusCode(
                StatusCodes.Status502BadGateway,
                new { mensaje = "No se pudo enviar la solicitud. Intenta más tarde." }),
            _ => throw new InvalidOperationException(
                $"Estado de solicitud de administrador no controlado: {resultado.Estado}.")
        };
    }

    // Quien tiene el rol de consejo solo ve su consejo; el Administrador del sistema ve todos.
    private bool VerTodosLosConsejos()
    {
        return !User.IsInRole(RolesConocidos.AdministradorConsejoSeccional);
    }

    private ObjectResult SinConsejo()
    {
        return StatusCode(
            StatusCodes.Status403Forbidden,
            new { mensaje = "El usuario no existe, está inactivo o no tiene un consejo seccional asignado." });
    }

    // Lee el identificador del usuario desde el claim sub del token.
    private bool TryObtenerUsuarioId(out Guid usuarioId)
    {
        return Guid.TryParse(User.FindFirst("sub")?.Value, out usuarioId);
    }

    private static MedidaResponse ConvertirRespuesta(MedidaDescongestion medida)
    {
        return new MedidaResponse(
            medida.Id,
            medida.ConsejoSeccionalId,
            medida.AcuerdoNumero,
            medida.AcuerdoAnio,
            medida.AcuerdoArchivo,
            medida.FechaInicio,
            medida.FechaFin,
            medida.Descripcion,
            medida.ResolucionNumero,
            medida.ResolucionAnio,
            medida.ResolucionArchivo,
            medida.FechaRegistroUtc,
            medida.CreadoPorUsuarioId,
            medida.Estado,
            medida.Activo);
    }
}
