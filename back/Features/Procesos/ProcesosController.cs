using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Runpd.Api.Features.Procesos.Contracts;
using Runpd.Api.Features.Roles;

namespace Runpd.Api.Features.Procesos;

/// <summary>
/// Expone los endpoints del despacho origen para registrar y enviar procesos de una medida.
/// Solo el Administrador del Despacho asignado al despacho origen puede consumirlos.
/// </summary>
[ApiController]
[Authorize(Roles = RolesConocidos.AdministradorDespacho)]
[Route("api/procesos")]
public sealed class ProcesosController : ControllerBase
{
    private readonly ProcesosService _servicio;
    private readonly ILogger<ProcesosController> _logger;

    /// <summary>
    /// Inicializa el controlador de procesos.
    /// </summary>
    /// <param name="servicio">Servicio que ejecuta las operaciones de procesos.</param>
    /// <param name="logger">Registro de eventos del controlador.</param>
    public ProcesosController(ProcesosService servicio, ILogger<ProcesosController> logger)
    {
        _servicio = servicio;
        _logger = logger;
    }

    /// <summary>
    /// Lista las medidas notificadas y vigentes donde el usuario administra un despacho origen.
    /// </summary>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    /// <returns>Las medidas del despacho origen, o 401 si el usuario no está activo.</returns>
    [HttpGet("medidas")]
    [ProducesResponseType(typeof(IReadOnlyList<MedidaOrigenResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<MedidaOrigenResponse>>> ObtenerMedidas(
        CancellationToken tokenCancelacion)
    {
        if (!TryObtenerUsuarioId(out var usuarioId))
        {
            return Unauthorized();
        }

        var medidas = await _servicio.ObtenerMedidasAsync(usuarioId, tokenCancelacion);
        if (medidas is null)
        {
            return Unauthorized(new { mensaje = "El usuario autenticado no existe o está inactivo." });
        }

        return Ok(medidas);
    }

    /// <summary>
    /// Lista los despachos origen que el usuario administra en alguna medida.
    /// </summary>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    /// <returns>Los despachos origen, o 401 si el usuario no está activo.</returns>
    [HttpGet("despachos")]
    [ProducesResponseType(typeof(IReadOnlyList<DespachoProcesoResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyList<DespachoProcesoResponse>>> ObtenerDespachos(
        CancellationToken tokenCancelacion)
    {
        if (!TryObtenerUsuarioId(out var usuarioId))
        {
            return Unauthorized();
        }

        var despachos = await _servicio.ObtenerDespachosOrigenAsync(usuarioId, tokenCancelacion);
        if (despachos is null)
        {
            return Unauthorized(new { mensaje = "El usuario autenticado no existe o está inactivo." });
        }

        return Ok(despachos);
    }

    /// <summary>
    /// Lista los procesos de una medida para el despacho origen indicado.
    /// </summary>
    /// <param name="medidaId">Identificador de la medida.</param>
    /// <param name="despachoOrigenId">Identificador del despacho origen.</param>
    /// <param name="consulta">Página, tamaño y búsqueda solicitados.</param>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    /// <returns>La página de procesos o el error correspondiente.</returns>
    [HttpGet("medidas/{medidaId:guid}/despachos/{despachoOrigenId:guid}/procesos")]
    [ProducesResponseType(typeof(ProcesosPaginadosResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProcesosPaginadosResponse>> Listar(
        Guid medidaId,
        Guid despachoOrigenId,
        [FromQuery] ListarProcesosQuery consulta,
        CancellationToken tokenCancelacion)
    {
        if (!TryObtenerUsuarioId(out var usuarioId))
        {
            return Unauthorized();
        }

        var resultado = await _servicio.ObtenerProcesosAsync(
            usuarioId,
            medidaId,
            despachoOrigenId,
            consulta,
            tokenCancelacion);

        if (resultado.Estado != EstadoOperacionProceso.Ok)
        {
            return ConvertirError(resultado.Estado);
        }

        return Ok(resultado.Datos);
    }

    /// <summary>
    /// Obtiene el detalle de un proceso registrado por el despacho origen.
    /// </summary>
    /// <param name="id">Identificador del proceso.</param>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    /// <returns>El proceso o el error correspondiente.</returns>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ProcesoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProcesoResponse>> ObtenerPorId(
        Guid id,
        CancellationToken tokenCancelacion)
    {
        if (!TryObtenerUsuarioId(out var usuarioId))
        {
            return Unauthorized();
        }

        var resultado = await _servicio.ObtenerDetalleAsync(usuarioId, id, tokenCancelacion);
        if (resultado.Estado != EstadoOperacionProceso.Ok)
        {
            return ConvertirError(resultado.Estado);
        }

        return Ok(resultado.Datos);
    }

    /// <summary>
    /// Registra un proceso pendiente de envío en una distribución de la medida.
    /// </summary>
    /// <param name="medidaId">Identificador de la medida.</param>
    /// <param name="despachoOrigenId">Identificador del despacho origen.</param>
    /// <param name="solicitud">Datos del proceso y sus partes.</param>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    /// <returns>El proceso creado (201) o el error correspondiente.</returns>
    [HttpPost("medidas/{medidaId:guid}/despachos/{despachoOrigenId:guid}/procesos")]
    [ProducesResponseType(typeof(ProcesoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProcesoResponse>> Crear(
        Guid medidaId,
        Guid despachoOrigenId,
        CrearProcesoRequest solicitud,
        CancellationToken tokenCancelacion)
    {
        if (!TryObtenerUsuarioId(out var usuarioId))
        {
            return Unauthorized();
        }

        var resultado = await _servicio.CrearAsync(
            usuarioId,
            medidaId,
            despachoOrigenId,
            solicitud,
            tokenCancelacion);

        if (resultado.Estado != EstadoOperacionProceso.Ok)
        {
            return ConvertirError(resultado.Estado);
        }

        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id = resultado.Datos!.Id },
            resultado.Datos);
    }

    /// <summary>
    /// Actualiza un proceso pendiente de envío.
    /// </summary>
    /// <param name="id">Identificador del proceso.</param>
    /// <param name="solicitud">Nuevos datos del proceso y sus partes.</param>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    /// <returns>El proceso actualizado o el error correspondiente.</returns>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ProcesoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProcesoResponse>> Actualizar(
        Guid id,
        ProcesoDatosRequest solicitud,
        CancellationToken tokenCancelacion)
    {
        if (!TryObtenerUsuarioId(out var usuarioId))
        {
            return Unauthorized();
        }

        var resultado = await _servicio.ActualizarAsync(usuarioId, id, solicitud, tokenCancelacion);
        if (resultado.Estado != EstadoOperacionProceso.Ok)
        {
            return ConvertirError(resultado.Estado);
        }

        return Ok(resultado.Datos);
    }

    /// <summary>
    /// Elimina lógicamente un proceso pendiente de envío.
    /// </summary>
    /// <param name="id">Identificador del proceso.</param>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    /// <returns>204 si se eliminó, o el error correspondiente.</returns>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Eliminar(Guid id, CancellationToken tokenCancelacion)
    {
        if (!TryObtenerUsuarioId(out var usuarioId))
        {
            return Unauthorized();
        }

        var resultado = await _servicio.EliminarAsync(usuarioId, id, tokenCancelacion);
        if (resultado.Estado != EstadoOperacionProceso.Ok)
        {
            return ConvertirError(resultado.Estado);
        }

        return NoContent();
    }

    /// <summary>
    /// Envía los procesos seleccionados al administrador del despacho destino de la distribución.
    /// </summary>
    /// <param name="medidaId">Identificador de la medida.</param>
    /// <param name="despachoOrigenId">Identificador del despacho origen.</param>
    /// <param name="solicitud">Distribución, procesos seleccionados y nota opcional.</param>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    /// <returns>El resultado del envío o el error correspondiente.</returns>
    [HttpPost("medidas/{medidaId:guid}/despachos/{despachoOrigenId:guid}/envios")]
    [ProducesResponseType(typeof(EnvioProcesosResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<ActionResult<EnvioProcesosResponse>> Enviar(
        Guid medidaId,
        Guid despachoOrigenId,
        EnvioProcesosRequest solicitud,
        CancellationToken tokenCancelacion)
    {
        if (!TryObtenerUsuarioId(out var usuarioId))
        {
            return Unauthorized();
        }

        ResultadoEnvioProcesos resultado;
        try
        {
            resultado = await _servicio.EnviarAsync(
                usuarioId,
                medidaId,
                despachoOrigenId,
                solicitud,
                tokenCancelacion);
        }
        catch (Exception excepcion)
        {
            _logger.LogError(
                excepcion,
                "No se pudo enviar la notificación de procesos. Medida {MedidaId}, despacho origen {DespachoOrigenId}.",
                medidaId,
                despachoOrigenId);

            return StatusCode(
                StatusCodes.Status502BadGateway,
                new
                {
                    mensaje = "No se pudo enviar la notificación al despacho destino. Los procesos continúan pendientes de envío."
                });
        }

        if (resultado.Estado != EstadoOperacionProceso.Ok)
        {
            return ConvertirError(resultado.Estado);
        }

        return Ok(resultado.Datos);
    }

    /// <summary>
    /// Obtiene los catálogos fijos del formulario de procesos.
    /// </summary>
    /// <returns>Estados procesales, tipos de persona y roles de parte.</returns>
    [HttpGet("catalogos")]
    [ProducesResponseType(typeof(CatalogosProcesosResponse), StatusCodes.Status200OK)]
    public ActionResult<CatalogosProcesosResponse> ObtenerCatalogos()
    {
        return Ok(ProcesosService.ObtenerCatalogos());
    }

    // Convierte el estado del servicio en la respuesta HTTP correspondiente.
    private ObjectResult ConvertirError(EstadoOperacionProceso estado)
    {
        return estado switch
        {
            EstadoOperacionProceso.UsuarioNoEncontrado => Unauthorized(
                new { mensaje = "El usuario autenticado no existe o está inactivo." }),
            EstadoOperacionProceso.UsuarioSinAsignacion => StatusCode(
                StatusCodes.Status403Forbidden,
                new { mensaje = "No tiene permiso para operar los procesos de esta medida." }),
            EstadoOperacionProceso.MedidaNoEncontrada => NotFound(
                new { mensaje = "No se encontró la medida solicitada." }),
            EstadoOperacionProceso.MedidaNoDisponible => Conflict(
                new { mensaje = "La medida no está notificada, está inactiva o ya venció." }),
            EstadoOperacionProceso.DistribucionNoValida => BadRequest(
                new { mensaje = "La distribución de destino no es válida para el despacho origen." }),
            EstadoOperacionProceso.CupoCompleto => Conflict(
                new { mensaje = "La distribución ya alcanzó el número de procesos autorizados." }),
            EstadoOperacionProceso.CodigoDuplicado => Conflict(
                new { mensaje = "Ya existe un proceso registrado con el mismo código." }),
            EstadoOperacionProceso.DatosInvalidos => BadRequest(
                new { mensaje = "Los datos del proceso o de sus partes no son válidos." }),
            EstadoOperacionProceso.ProcesoNoEncontrado => NotFound(
                new { mensaje = "No se encontró el proceso solicitado." }),
            EstadoOperacionProceso.ProcesoEnviado => Conflict(
                new { mensaje = "El proceso ya fue enviado al despacho destino y no se puede modificar." }),
            EstadoOperacionProceso.SinProcesos => BadRequest(
                new { mensaje = "Seleccione al menos un proceso para enviar." }),
            EstadoOperacionProceso.DestinoSinAdministrador => Conflict(
                new { mensaje = "El despacho destino no tiene un administrador activo con correo registrado en la medida." }),
            _ => throw new InvalidOperationException(
                $"Estado de operación de proceso no controlado: {estado}.")
        };
    }

    // Lee el identificador del usuario desde el claim sub del token.
    private bool TryObtenerUsuarioId(out Guid usuarioId)
    {
        return Guid.TryParse(User.FindFirst("sub")?.Value, out usuarioId);
    }
}
