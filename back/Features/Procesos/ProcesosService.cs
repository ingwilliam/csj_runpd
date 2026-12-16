using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Runpd.Api.Features.Autenticacion.Correo;
using Runpd.Api.Features.Despachos;
using Runpd.Api.Features.Medidas;
using Runpd.Api.Features.Procesos.Contracts;
using Runpd.Api.Features.Roles;
using Runpd.Api.Infrastructure.Persistence;

namespace Runpd.Api.Features.Procesos;

/// <summary>
/// Ejecuta las operaciones del despacho origen sobre los procesos de una medida de descongestión.
/// </summary>
public sealed class ProcesosService
{
    private const string EstadoMedidaNotificada = "Notificada";
    private const string CollationBusqueda = "Latin1_General_CI_AI";

    private readonly RunpdDbContext _contexto;
    private readonly IServicioCorreo _servicioCorreo;
    private readonly ILogger<ProcesosService> _logger;

    /// <summary>
    /// Inicializa el servicio de procesos.
    /// </summary>
    /// <param name="contexto">Contexto de acceso a la base de datos.</param>
    /// <param name="servicioCorreo">Servicio para enviar la notificación al despacho destino.</param>
    /// <param name="logger">Registro de eventos del servicio.</param>
    public ProcesosService(
        RunpdDbContext contexto,
        IServicioCorreo servicioCorreo,
        ILogger<ProcesosService> logger)
    {
        _contexto = contexto;
        _servicioCorreo = servicioCorreo;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene las medidas notificadas, activas y vigentes en las que el usuario es administrador
    /// del despacho origen de al menos una distribución.
    /// </summary>
    /// <param name="usuarioId">Usuario autenticado.</param>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    /// <returns>Las medidas del despacho origen, o <see langword="null"/> si el usuario no existe o está inactivo.</returns>
    public async Task<IReadOnlyList<MedidaOrigenResponse>?> ObtenerMedidasAsync(
        Guid usuarioId,
        CancellationToken tokenCancelacion)
    {
        if (!await UsuarioActivoAsync(usuarioId, tokenCancelacion))
        {
            return null;
        }

        // Paso 1: obtener el despacho y el consejo asignados al usuario.
        var asignacionUsuario = await _contexto.Usuarios
            .AsNoTracking()
            .Where(usuario => usuario.Id == usuarioId && usuario.Activo)
            .Select(usuario => new { usuario.DespachoId, usuario.ConsejoSeccionalId })
            .SingleOrDefaultAsync(tokenCancelacion);

        if (asignacionUsuario?.DespachoId is not Guid despachoId
            || asignacionUsuario.ConsejoSeccionalId is not Guid consejoSeccionalId)
        {
            return Array.Empty<MedidaOrigenResponse>();
        }

        // Paso 2: filtrar las medidas notificadas, activas, no vencidas y del mismo consejo.
        var hoy = DateOnly.FromDateTime(DateTime.UtcNow);
        var medidasValidas = await _contexto.MedidasDescongestion
            .AsNoTracking()
            .Where(medida => medida.Activo
                && medida.Estado == EstadoMedidaNotificada
                && medida.FechaFin >= hoy
                && medida.ConsejoSeccionalId == consejoSeccionalId)
            .Select(medida => medida.Id)
            .ToListAsync(tokenCancelacion);

        if (medidasValidas.Count == 0)
        {
            return Array.Empty<MedidaOrigenResponse>();
        }

        // Paso 3: obtener las medidas donde el despacho del usuario es origen.
        var origenesDelUsuario = await _contexto.MedidasDistribuciones
            .AsNoTracking()
            .Where(distribucion => medidasValidas.Contains(distribucion.MedidaId)
                && distribucion.DespachoOrigenId == despachoId)
            .Select(distribucion => new { distribucion.MedidaId, distribucion.DespachoOrigenId })
            .Distinct()
            .ToListAsync(tokenCancelacion);

        if (origenesDelUsuario.Count == 0)
        {
            return Array.Empty<MedidaOrigenResponse>();
        }

        // Paso 4: armar el resumen de cada medida para el despacho origen.
        var resultado = new List<MedidaOrigenResponse>();
        foreach (var origen in origenesDelUsuario)
        {
            var medida = await CargarMedidaOrigenAsync(origen.MedidaId, origen.DespachoOrigenId, tokenCancelacion);
            if (medida is not null)
            {
                resultado.Add(medida);
            }
        }

        return resultado
            .OrderByDescending(medida => medida.FechaRegistroUtc)
            .ThenBy(medida => medida.AcuerdoNumero)
            .ToList();
    }

    /// <summary>
    /// Obtiene los despachos origen que el usuario administra en alguna medida.
    /// </summary>
    /// <param name="usuarioId">Usuario autenticado.</param>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    /// <returns>Los despachos origen, o <see langword="null"/> si el usuario no existe o está inactivo.</returns>
    public async Task<IReadOnlyList<DespachoProcesoResponse>?> ObtenerDespachosOrigenAsync(
        Guid usuarioId,
        CancellationToken tokenCancelacion)
    {
        if (!await UsuarioActivoAsync(usuarioId, tokenCancelacion))
        {
            return null;
        }

        var despachoId = await _contexto.Usuarios
            .AsNoTracking()
            .Where(usuario => usuario.Id == usuarioId && usuario.Activo)
            .Select(usuario => usuario.DespachoId)
            .SingleOrDefaultAsync(tokenCancelacion);

        if (despachoId is null)
        {
            return Array.Empty<DespachoProcesoResponse>();
        }

        var tieneOrigen = await _contexto.MedidasDistribuciones
            .AsNoTracking()
            .AnyAsync(
                distribucion => distribucion.DespachoOrigenId == despachoId.Value,
                tokenCancelacion);

        if (!tieneOrigen)
        {
            return Array.Empty<DespachoProcesoResponse>();
        }

        var despacho = await _contexto.Despachos
            .AsNoTracking()
            .SingleOrDefaultAsync(despachoActual => despachoActual.Id == despachoId.Value, tokenCancelacion);

        if (despacho is null)
        {
            return Array.Empty<DespachoProcesoResponse>();
        }

        return new[] { await ConstruirDespachoProcesoAsync(despacho, tokenCancelacion) };
    }

    /// <summary>
    /// Obtiene una página de procesos de una medida para el despacho origen indicado.
    /// </summary>
    /// <param name="usuarioId">Usuario autenticado.</param>
    /// <param name="medidaId">Medida seleccionada.</param>
    /// <param name="despachoOrigenId">Despacho origen del usuario en la medida.</param>
    /// <param name="consulta">Página, tamaño y búsqueda solicitados.</param>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    /// <returns>La página de procesos o el motivo del rechazo.</returns>
    public async Task<ResultadoListadoProcesos> ObtenerProcesosAsync(
        Guid usuarioId,
        Guid medidaId,
        Guid despachoOrigenId,
        ListarProcesosQuery consulta,
        CancellationToken tokenCancelacion)
    {
        if (!await UsuarioActivoAsync(usuarioId, tokenCancelacion))
        {
            return new ResultadoListadoProcesos(EstadoOperacionProceso.UsuarioNoEncontrado, null);
        }

        if (!await TieneAsignacionAsync(usuarioId, despachoOrigenId, null, tokenCancelacion))
        {
            return new ResultadoListadoProcesos(EstadoOperacionProceso.UsuarioSinAsignacion, null);
        }

        var medida = await CargarMedidaOrigenAsync(medidaId, despachoOrigenId, tokenCancelacion);
        if (medida is null)
        {
            return new ResultadoListadoProcesos(EstadoOperacionProceso.MedidaNoEncontrada, null);
        }

        if (!await TieneAsignacionAsync(
            usuarioId,
            despachoOrigenId,
            medida.ConsejoSeccionalId,
            tokenCancelacion))
        {
            return new ResultadoListadoProcesos(EstadoOperacionProceso.UsuarioSinAsignacion, null);
        }

        // Paso 1: limitar los procesos a las distribuciones del despacho origen.
        var distribuciones = medida.Destinos.Select(destino => destino.DistribucionId).ToList();
        var procesos = _contexto.ProcesosDescongestion
            .AsNoTracking()
            .Where(proceso => proceso.MedidaId == medidaId
                && proceso.Activo
                && distribuciones.Contains(proceso.DistribucionId));

        // Paso 2: cada palabra debe coincidir con el código o con una parte del proceso.
        // La colación mantiene la búsqueda sin distinguir mayúsculas ni tildes.
        var terminos = (consulta.Busqueda ?? string.Empty)
            .Split(
                (char[]?)null,
                StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();

        foreach (var termino in terminos)
        {
            procesos = procesos.Where(proceso =>
                EF.Functions.Collate(proceso.Codigo, CollationBusqueda).Contains(termino)
                || proceso.Partes.Any(parte =>
                    (parte.PrimerNombre != null
                        && EF.Functions.Collate(parte.PrimerNombre, CollationBusqueda).Contains(termino))
                    || (parte.SegundoNombre != null
                        && EF.Functions.Collate(parte.SegundoNombre, CollationBusqueda).Contains(termino))
                    || (parte.PrimerApellido != null
                        && EF.Functions.Collate(parte.PrimerApellido, CollationBusqueda).Contains(termino))
                    || (parte.SegundoApellido != null
                        && EF.Functions.Collate(parte.SegundoApellido, CollationBusqueda).Contains(termino))
                    || (parte.RazonSocial != null
                        && EF.Functions.Collate(parte.RazonSocial, CollationBusqueda).Contains(termino))));
        }

        // Paso 3: contar y obtener la página con sus partes.
        var total = await procesos.CountAsync(tokenCancelacion);
        var totalPaginas = total == 0 ? 0 : (int)Math.Ceiling(total / (double)consulta.Tamano);
        var items = await procesos
            .Include(proceso => proceso.Partes)
            .OrderBy(proceso => proceso.EstadoEnvio == EstadosEnvioProceso.Enviado ? 1 : 0)
            .ThenBy(proceso => proceso.Codigo)
            .Skip((consulta.Pagina - 1) * consulta.Tamano)
            .Take(consulta.Tamano)
            .ToListAsync(tokenCancelacion);

        var destinos = medida.Destinos.ToDictionary(destino => destino.DistribucionId);
        var respuesta = items
            .Select(proceso =>
            {
                var destino = destinos[proceso.DistribucionId];
                return ConstruirProcesoResponse(
                    proceso,
                    destino.DespachoId,
                    destino.Codigo,
                    destino.Nombre);
            })
            .ToList();

        return new ResultadoListadoProcesos(
            EstadoOperacionProceso.Ok,
            new ProcesosPaginadosResponse(medida, respuesta, consulta.Pagina, consulta.Tamano, total, totalPaginas));
    }

    /// <summary>
    /// Obtiene el detalle de un proceso del despacho origen del usuario.
    /// </summary>
    /// <param name="usuarioId">Usuario autenticado.</param>
    /// <param name="id">Identificador del proceso.</param>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    /// <returns>El proceso o el motivo del rechazo.</returns>
    public async Task<ResultadoProceso> ObtenerDetalleAsync(
        Guid usuarioId,
        Guid id,
        CancellationToken tokenCancelacion)
    {
        if (!await UsuarioActivoAsync(usuarioId, tokenCancelacion))
        {
            return new ResultadoProceso(EstadoOperacionProceso.UsuarioNoEncontrado, null);
        }

        var proceso = await _contexto.ProcesosDescongestion
            .AsNoTracking()
            .Include(procesoActual => procesoActual.Partes)
            .SingleOrDefaultAsync(procesoActual => procesoActual.Id == id && procesoActual.Activo, tokenCancelacion);

        if (proceso is null)
        {
            return new ResultadoProceso(EstadoOperacionProceso.ProcesoNoEncontrado, null);
        }

        var distribucion = await _contexto.MedidasDistribuciones
            .AsNoTracking()
            .SingleOrDefaultAsync(distribucionActual => distribucionActual.Id == proceso.DistribucionId, tokenCancelacion);

        if (distribucion is null)
        {
            return new ResultadoProceso(EstadoOperacionProceso.DistribucionNoValida, null);
        }

        var medida = await _contexto.MedidasDescongestion
            .AsNoTracking()
            .SingleOrDefaultAsync(medidaActual => medidaActual.Id == proceso.MedidaId, tokenCancelacion);

        if (medida is null)
        {
            return new ResultadoProceso(EstadoOperacionProceso.MedidaNoEncontrada, null);
        }

        if (!await TieneAsignacionAsync(
            usuarioId,
            distribucion.DespachoOrigenId,
            medida.ConsejoSeccionalId,
            tokenCancelacion))
        {
            return new ResultadoProceso(EstadoOperacionProceso.UsuarioSinAsignacion, null);
        }

        var despachoDestino = await _contexto.Despachos
            .AsNoTracking()
            .SingleOrDefaultAsync(despacho => despacho.Id == distribucion.DespachoDestinoId, tokenCancelacion);

        if (despachoDestino is null)
        {
            return new ResultadoProceso(EstadoOperacionProceso.DistribucionNoValida, null);
        }

        var item = ConstruirProcesoResponse(
            proceso,
            despachoDestino.Id,
            despachoDestino.Codigo,
            despachoDestino.Nombre);

        return new ResultadoProceso(EstadoOperacionProceso.Ok, item);
    }

    /// <summary>
    /// Registra un proceso pendiente de envío en la distribución indicada.
    /// </summary>
    /// <param name="usuarioId">Usuario autenticado.</param>
    /// <param name="medidaId">Medida a la que pertenece la distribución.</param>
    /// <param name="despachoOrigenId">Despacho origen del usuario en la medida.</param>
    /// <param name="solicitud">Datos del proceso y sus partes.</param>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    /// <returns>El proceso creado o el motivo del rechazo.</returns>
    public async Task<ResultadoProceso> CrearAsync(
        Guid usuarioId,
        Guid medidaId,
        Guid despachoOrigenId,
        CrearProcesoRequest solicitud,
        CancellationToken tokenCancelacion)
    {
        var contexto = await ObtenerContextoOrigenAsync(
            usuarioId,
            medidaId,
            despachoOrigenId,
            solicitud.DistribucionId,
            exigirDisponible: true,
            tokenCancelacion);

        if (contexto.Estado != EstadoOperacionProceso.Ok)
        {
            return new ResultadoProceso(contexto.Estado, null);
        }

        var datos = ValidarDatosProceso(solicitud);
        if (datos is null)
        {
            return new ResultadoProceso(EstadoOperacionProceso.DatosInvalidos, null);
        }

        if (await ExisteCodigoActivoAsync(datos.Codigo, null, tokenCancelacion))
        {
            return new ResultadoProceso(EstadoOperacionProceso.CodigoDuplicado, null);
        }

        // El cupo se valida dentro de una transacción serializable para evitar sobrecupo concurrente.
        await using var transaccion = await _contexto.Database.BeginTransactionAsync(
            IsolationLevel.Serializable,
            tokenCancelacion);

        var registrados = await _contexto.ProcesosDescongestion
            .CountAsync(
                proceso => proceso.DistribucionId == contexto.Distribucion!.Id && proceso.Activo,
                tokenCancelacion);

        if (registrados >= contexto.Distribucion!.ProcesosAutorizados)
        {
            return new ResultadoProceso(EstadoOperacionProceso.CupoCompleto, null);
        }

        var procesoNuevo = new ProcesoDescongestion(
            medidaId,
            contexto.Distribucion.Id,
            datos.Codigo,
            datos.EstadoProceso,
            datos.FechaUltimaActuacion,
            datos.LinkProceso,
            datos.Observaciones);

        foreach (var parte in datos.Partes)
        {
            procesoNuevo.Partes.Add(CrearParte(procesoNuevo.Id, parte));
        }

        _contexto.ProcesosDescongestion.Add(procesoNuevo);

        try
        {
            await _contexto.SaveChangesAsync(tokenCancelacion);
            await transaccion.CommitAsync(tokenCancelacion);
        }
        catch (DbUpdateException excepcion) when (EsViolacionDeIndiceUnico(excepcion))
        {
            await transaccion.RollbackAsync(tokenCancelacion);
            return new ResultadoProceso(EstadoOperacionProceso.CodigoDuplicado, null);
        }
        catch (DbUpdateException excepcion) when (EsViolacionDeClaveForanea(excepcion))
        {
            await transaccion.RollbackAsync(tokenCancelacion);
            return new ResultadoProceso(EstadoOperacionProceso.DistribucionNoValida, null);
        }

        var item = ConstruirProcesoResponse(
            procesoNuevo,
            contexto.DespachoDestino!.Id,
            contexto.DespachoDestino.Codigo,
            contexto.DespachoDestino.Nombre);

        return new ResultadoProceso(EstadoOperacionProceso.Ok, item);
    }

    /// <summary>
    /// Actualiza un proceso pendiente de envío.
    /// </summary>
    /// <param name="usuarioId">Usuario autenticado.</param>
    /// <param name="id">Identificador del proceso.</param>
    /// <param name="solicitud">Nuevos datos del proceso y sus partes.</param>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    /// <returns>El proceso actualizado o el motivo del rechazo.</returns>
    public async Task<ResultadoProceso> ActualizarAsync(
        Guid usuarioId,
        Guid id,
        ProcesoDatosRequest solicitud,
        CancellationToken tokenCancelacion)
    {
        if (!await UsuarioActivoAsync(usuarioId, tokenCancelacion))
        {
            return new ResultadoProceso(EstadoOperacionProceso.UsuarioNoEncontrado, null);
        }

        var proceso = await _contexto.ProcesosDescongestion
            .Include(procesoActual => procesoActual.Partes)
            .SingleOrDefaultAsync(procesoActual => procesoActual.Id == id && procesoActual.Activo, tokenCancelacion);

        if (proceso is null)
        {
            return new ResultadoProceso(EstadoOperacionProceso.ProcesoNoEncontrado, null);
        }

        if (proceso.EstadoEnvio != EstadosEnvioProceso.Pendiente)
        {
            return new ResultadoProceso(EstadoOperacionProceso.ProcesoEnviado, null);
        }

        var distribucion = await _contexto.MedidasDistribuciones
            .AsNoTracking()
            .SingleOrDefaultAsync(distribucionActual => distribucionActual.Id == proceso.DistribucionId, tokenCancelacion);

        if (distribucion is null)
        {
            return new ResultadoProceso(EstadoOperacionProceso.DistribucionNoValida, null);
        }

        var contexto = await ObtenerContextoOrigenAsync(
            usuarioId,
            proceso.MedidaId,
            distribucion.DespachoOrigenId,
            proceso.DistribucionId,
            exigirDisponible: true,
            tokenCancelacion);

        if (contexto.Estado != EstadoOperacionProceso.Ok)
        {
            return new ResultadoProceso(contexto.Estado, null);
        }

        var datos = ValidarDatosProceso(solicitud);
        if (datos is null)
        {
            return new ResultadoProceso(EstadoOperacionProceso.DatosInvalidos, null);
        }

        if (await ExisteCodigoActivoAsync(datos.Codigo, proceso.Id, tokenCancelacion))
        {
            return new ResultadoProceso(EstadoOperacionProceso.CodigoDuplicado, null);
        }

        proceso.Actualizar(
            datos.EstadoProceso,
            datos.FechaUltimaActuacion,
            datos.LinkProceso,
            datos.Observaciones);

        // Las partes actuales se eliminan y se reemplazan por las nuevas.
        _contexto.ProcesosPartes.RemoveRange(proceso.Partes.ToList());
        proceso.Partes.Clear();

        foreach (var parte in datos.Partes)
        {
            proceso.Partes.Add(CrearParte(proceso.Id, parte));
        }

        try
        {
            await _contexto.SaveChangesAsync(tokenCancelacion);
        }
        catch (DbUpdateException excepcion) when (EsViolacionDeIndiceUnico(excepcion))
        {
            return new ResultadoProceso(EstadoOperacionProceso.CodigoDuplicado, null);
        }

        var item = ConstruirProcesoResponse(
            proceso,
            contexto.DespachoDestino!.Id,
            contexto.DespachoDestino.Codigo,
            contexto.DespachoDestino.Nombre);

        return new ResultadoProceso(EstadoOperacionProceso.Ok, item);
    }

    /// <summary>
    /// Elimina lógicamente un proceso pendiente de envío.
    /// </summary>
    /// <param name="usuarioId">Usuario autenticado.</param>
    /// <param name="id">Identificador del proceso.</param>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    /// <returns>El resultado de la operación.</returns>
    public async Task<ResultadoProceso> EliminarAsync(
        Guid usuarioId,
        Guid id,
        CancellationToken tokenCancelacion)
    {
        if (!await UsuarioActivoAsync(usuarioId, tokenCancelacion))
        {
            return new ResultadoProceso(EstadoOperacionProceso.UsuarioNoEncontrado, null);
        }

        var proceso = await _contexto.ProcesosDescongestion
            .SingleOrDefaultAsync(procesoActual => procesoActual.Id == id && procesoActual.Activo, tokenCancelacion);

        if (proceso is null)
        {
            return new ResultadoProceso(EstadoOperacionProceso.ProcesoNoEncontrado, null);
        }

        if (proceso.EstadoEnvio != EstadosEnvioProceso.Pendiente)
        {
            return new ResultadoProceso(EstadoOperacionProceso.ProcesoEnviado, null);
        }

        var distribucion = await _contexto.MedidasDistribuciones
            .AsNoTracking()
            .SingleOrDefaultAsync(distribucionActual => distribucionActual.Id == proceso.DistribucionId, tokenCancelacion);

        if (distribucion is null)
        {
            return new ResultadoProceso(EstadoOperacionProceso.DistribucionNoValida, null);
        }

        var medida = await _contexto.MedidasDescongestion
            .AsNoTracking()
            .SingleOrDefaultAsync(medidaActual => medidaActual.Id == proceso.MedidaId, tokenCancelacion);

        if (medida is null)
        {
            return new ResultadoProceso(EstadoOperacionProceso.MedidaNoEncontrada, null);
        }

        if (!await TieneAsignacionAsync(
            usuarioId,
            distribucion.DespachoOrigenId,
            medida.ConsejoSeccionalId,
            tokenCancelacion))
        {
            return new ResultadoProceso(EstadoOperacionProceso.UsuarioSinAsignacion, null);
        }

        proceso.Desactivar();
        await _contexto.SaveChangesAsync(tokenCancelacion);

        return new ResultadoProceso(EstadoOperacionProceso.Ok, null);
    }

    /// <summary>
    /// Envía los procesos seleccionados al administrador del despacho destino de la distribución.
    /// </summary>
    /// <param name="usuarioId">Usuario autenticado.</param>
    /// <param name="medidaId">Medida de la distribución.</param>
    /// <param name="despachoOrigenId">Despacho origen del usuario en la medida.</param>
    /// <param name="solicitud">Distribución, procesos seleccionados y nota opcional.</param>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    /// <returns>El resultado del envío o el motivo del rechazo.</returns>
    public async Task<ResultadoEnvioProcesos> EnviarAsync(
        Guid usuarioId,
        Guid medidaId,
        Guid despachoOrigenId,
        EnvioProcesosRequest solicitud,
        CancellationToken tokenCancelacion)
    {
        if (solicitud.ProcesoIds.Count == 0)
        {
            return new ResultadoEnvioProcesos(EstadoOperacionProceso.SinProcesos, null);
        }

        var contexto = await ObtenerContextoOrigenAsync(
            usuarioId,
            medidaId,
            despachoOrigenId,
            solicitud.DistribucionId,
            exigirDisponible: true,
            tokenCancelacion);

        if (contexto.Estado != EstadoOperacionProceso.Ok)
        {
            return new ResultadoEnvioProcesos(contexto.Estado, null);
        }

        var ids = solicitud.ProcesoIds.Distinct().ToList();
        var procesos = await _contexto.ProcesosDescongestion
            .Include(proceso => proceso.Partes)
            .Where(proceso => ids.Contains(proceso.Id)
                && proceso.Activo
                && proceso.MedidaId == medidaId
                && proceso.DistribucionId == contexto.Distribucion!.Id)
            .ToListAsync(tokenCancelacion);

        if (procesos.Count != ids.Count)
        {
            return new ResultadoEnvioProcesos(EstadoOperacionProceso.ProcesoNoEncontrado, null);
        }

        if (procesos.Any(proceso => proceso.EstadoEnvio != EstadosEnvioProceso.Pendiente))
        {
            return new ResultadoEnvioProcesos(EstadoOperacionProceso.ProcesoEnviado, null);
        }

        // El despacho destino debe tener un administrador activo con correo.
        var administradorDestino = await (
            from usuario in _contexto.Usuarios.AsNoTracking()
            where usuario.Activo
                && usuario.DespachoId == contexto.Distribucion!.DespachoDestinoId
                && usuario.ConsejoSeccionalId == contexto.Medida!.ConsejoSeccionalId
                && usuario.Roles.Any(asignacion =>
                    asignacion.Rol.Nombre == RolesConocidos.AdministradorDespacho)
            select new
            {
                usuario.Id,
                usuario.PrimerNombre,
                usuario.SegundoNombre,
                usuario.PrimerApellido,
                usuario.SegundoApellido,
                usuario.CorreoElectronico,
                usuario.Activo
            })
            .SingleOrDefaultAsync(tokenCancelacion);

        if (administradorDestino is null
            || !administradorDestino.Activo
            || string.IsNullOrWhiteSpace(administradorDestino.CorreoElectronico))
        {
            return new ResultadoEnvioProcesos(EstadoOperacionProceso.DestinoSinAdministrador, null);
        }

        // El consejo seccional de la medida recibe copia de la notificación.
        var correosCopia = await (
            from usuario in _contexto.Usuarios.AsNoTracking()
            join asignacion in _contexto.UsuariosRoles.AsNoTracking()
                on usuario.Id equals asignacion.UsuarioId
            join rol in _contexto.Roles.AsNoTracking()
                on asignacion.RolId equals rol.Id
            where usuario.Activo
                && usuario.ConsejoSeccionalId == contexto.Medida!.ConsejoSeccionalId
                && rol.Activo
                && rol.Nombre == RolesConocidos.AdministradorConsejoSeccional
            select usuario.CorreoElectronico)
            .Distinct()
            .ToListAsync(tokenCancelacion);

        var copias = correosCopia
            .Where(correo => !string.IsNullOrWhiteSpace(correo))
            .Where(correo => !string.Equals(
                correo,
                administradorDestino.CorreoElectronico,
                StringComparison.OrdinalIgnoreCase))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (copias.Count == 0)
        {
            _logger.LogWarning(
                "No se encontraron administradores activos del consejo seccional {ConsejoSeccionalId} para copiar la notificación de la medida {MedidaId}.",
                contexto.Medida!.ConsejoSeccionalId,
                medidaId);
        }

        var despachoOrigen = await _contexto.Despachos
            .AsNoTracking()
            .SingleAsync(despacho => despacho.Id == despachoOrigenId, tokenCancelacion);

        var consejoNombre = await _contexto.MaestraConsejosSeccionales
            .AsNoTracking()
            .Where(consejo => consejo.Id == contexto.Medida!.ConsejoSeccionalId)
            .Select(consejo => consejo.Nombre)
            .SingleAsync(tokenCancelacion);

        var usuarioOrigen = await _contexto.Usuarios
            .AsNoTracking()
            .SingleAsync(usuario => usuario.Id == usuarioId, tokenCancelacion);

        var nombreAdministradorDestino = ConstruirNombreCompleto(
            administradorDestino.PrimerNombre,
            administradorDestino.SegundoNombre,
            administradorDestino.PrimerApellido,
            administradorDestino.SegundoApellido);

        var nombreAdministradorOrigen = ConstruirNombreCompleto(
            usuarioOrigen.PrimerNombre,
            usuarioOrigen.SegundoNombre,
            usuarioOrigen.PrimerApellido,
            usuarioOrigen.SegundoApellido);

        var nota = NormalizarTextoOpcional(solicitud.Nota);
        var fechaEnvio = DateTime.UtcNow;

        var datosNotificacion = new DatoNotificacionProcesos(
            ConsejoSeccional: consejoNombre,
            AcuerdoNumero: contexto.Medida!.AcuerdoNumero,
            AcuerdoAnio: contexto.Medida.AcuerdoAnio,
            ResolucionNumero: contexto.Medida.ResolucionNumero,
            ResolucionAnio: contexto.Medida.ResolucionAnio,
            FechaInicio: contexto.Medida.FechaInicio,
            FechaFin: contexto.Medida.FechaFin,
            FechaEnvio: fechaEnvio,
            NombreDespachoOrigen: despachoOrigen.Nombre,
            CodigoDespachoOrigen: despachoOrigen.Codigo,
            NombreAdministradorOrigen: nombreAdministradorOrigen,
            NombreDespachoDestino: contexto.DespachoDestino!.Nombre,
            CodigoDespachoDestino: contexto.DespachoDestino.Codigo,
            NombreAdministradorDestino: nombreAdministradorDestino,
            Nota: nota,
            Procesos: procesos
                .OrderBy(proceso => proceso.Codigo)
                .Select(ConstruirProcesoNotificado)
                .ToList());

        // Si el correo falla, la excepción se propaga y los procesos no se marcan como enviados.
        await _servicioCorreo.EnviarNotificacionProcesosAsync(
            administradorDestino.CorreoElectronico,
            copias,
            datosNotificacion,
            tokenCancelacion);

        foreach (var proceso in procesos)
        {
            proceso.MarcarEnviado(usuarioId, nota, fechaEnvio);
        }

        await _contexto.SaveChangesAsync(tokenCancelacion);

        return new ResultadoEnvioProcesos(
            EstadoOperacionProceso.Ok,
            new EnvioProcesosResponse(
                procesos.Count,
                nombreAdministradorDestino,
                administradorDestino.CorreoElectronico,
                copias,
                fechaEnvio));
    }

    /// <summary>
    /// Obtiene los catálogos fijos que alimentan el formulario de procesos.
    /// </summary>
    /// <returns>Estados procesales, tipos de persona y roles de parte.</returns>
    public static CatalogosProcesosResponse ObtenerCatalogos()
    {
        return new CatalogosProcesosResponse(
            EstadosProcesoDescongestion.Catalogo,
            [TiposPersonaProceso.Natural, TiposPersonaProceso.Juridica],
            [RolesParteProceso.Demandante, RolesParteProceso.Demandado]);
    }

    // Carga el resumen completo de una medida para un despacho origen.
    private async Task<MedidaOrigenResponse?> CargarMedidaOrigenAsync(
        Guid medidaId,
        Guid despachoOrigenId,
        CancellationToken tokenCancelacion)
    {
        var medidaInfo = await (
            from medida in _contexto.MedidasDescongestion.AsNoTracking()
            join consejo in _contexto.MaestraConsejosSeccionales.AsNoTracking()
                on medida.ConsejoSeccionalId equals consejo.Id
            where medida.Id == medidaId
            select new { Medida = medida, ConsejoNombre = consejo.Nombre })
            .SingleOrDefaultAsync(tokenCancelacion);

        if (medidaInfo is null)
        {
            return null;
        }

        var distribuciones = await _contexto.MedidasDistribuciones
            .AsNoTracking()
            .Where(distribucion => distribucion.MedidaId == medidaId
                && distribucion.DespachoOrigenId == despachoOrigenId)
            .ToListAsync(tokenCancelacion);

        if (distribuciones.Count == 0)
        {
            return null;
        }

        var idsDespachos = distribuciones
            .Select(distribucion => distribucion.DespachoDestinoId)
            .Append(despachoOrigenId)
            .Distinct()
            .ToList();

        var despachos = await _contexto.Despachos
            .AsNoTracking()
            .Where(despacho => idsDespachos.Contains(despacho.Id))
            .ToDictionaryAsync(despacho => despacho.Id, tokenCancelacion);

        if (!despachos.TryGetValue(despachoOrigenId, out var despachoOrigen))
        {
            return null;
        }

        var idsDistribuciones = distribuciones.Select(distribucion => distribucion.Id).ToList();
        var conteos = await _contexto.ProcesosDescongestion
            .AsNoTracking()
            .Where(proceso => proceso.Activo && idsDistribuciones.Contains(proceso.DistribucionId))
            .GroupBy(proceso => new { proceso.DistribucionId, proceso.EstadoEnvio })
            .Select(grupo => new
            {
                grupo.Key.DistribucionId,
                grupo.Key.EstadoEnvio,
                Total = grupo.Count()
            })
            .ToListAsync(tokenCancelacion);

        var idsDestinos = distribuciones.Select(distribucion => distribucion.DespachoDestinoId).Distinct().ToList();
        var usuarios = await _contexto.Usuarios
            .AsNoTracking()
            .Where(usuario => usuario.Activo
                && usuario.DespachoId != null
                && idsDestinos.Contains(usuario.DespachoId.Value)
                && usuario.ConsejoSeccionalId == medidaInfo.Medida.ConsejoSeccionalId
                && usuario.Roles.Any(asignacion =>
                    asignacion.Rol.Nombre == RolesConocidos.AdministradorDespacho))
            .ToListAsync(tokenCancelacion);

        var administradoresPorDespacho = usuarios
            .Where(usuario => usuario.DespachoId is not null)
            .ToDictionary(usuario => usuario.DespachoId!.Value);

        var destinos = new List<DestinoDistribucionResponse>();
        foreach (var distribucion in distribuciones.OrderBy(distribucion => despachos[distribucion.DespachoDestinoId].Codigo))
        {
            var despachoDestino = despachos[distribucion.DespachoDestinoId];
            var conteosDestino = conteos.Where(conteo => conteo.DistribucionId == distribucion.Id).ToList();
            var registrados = conteosDestino.Sum(conteo => conteo.Total);
            var pendientes = conteosDestino
                .Where(conteo => conteo.EstadoEnvio == EstadosEnvioProceso.Pendiente)
                .Sum(conteo => conteo.Total);
            var enviados = conteosDestino
                .Where(conteo => conteo.EstadoEnvio == EstadosEnvioProceso.Enviado)
                .Sum(conteo => conteo.Total);

            var administrador = administradoresPorDespacho.GetValueOrDefault(
                distribucion.DespachoDestinoId);

            AdministradorProcesoResponse? administradorResponse = null;
            if (administrador is not null)
            {
                administradorResponse = new AdministradorProcesoResponse(
                    administrador.Id,
                    ConstruirNombreCompleto(
                        administrador.PrimerNombre,
                        administrador.SegundoNombre,
                        administrador.PrimerApellido,
                        administrador.SegundoApellido),
                    administrador.CorreoElectronico,
                    administrador.Activo);
            }

            destinos.Add(new DestinoDistribucionResponse(
                distribucion.Id,
                despachoDestino.Id,
                despachoDestino.Codigo,
                despachoDestino.Nombre,
                distribucion.ProcesosAutorizados,
                registrados,
                pendientes,
                enviados,
                administradorResponse));
        }

        var despachoOrigenResponse = await ConstruirDespachoProcesoAsync(despachoOrigen, tokenCancelacion);
        var procesosAutorizados = destinos.Sum(destino => destino.ProcesosAutorizados);
        var procesosRegistrados = destinos.Sum(destino => destino.ProcesosRegistrados);
        var procesosPendientes = destinos.Sum(destino => destino.ProcesosPendientes);
        var procesosEnviados = destinos.Sum(destino => destino.ProcesosEnviados);

        return new MedidaOrigenResponse(
            medidaInfo.Medida.Id,
            despachoOrigenId,
            medidaInfo.Medida.ConsejoSeccionalId,
            medidaInfo.ConsejoNombre,
            medidaInfo.Medida.AcuerdoNumero,
            medidaInfo.Medida.AcuerdoAnio,
            medidaInfo.Medida.ResolucionNumero,
            medidaInfo.Medida.ResolucionAnio,
            medidaInfo.Medida.FechaInicio,
            medidaInfo.Medida.FechaFin,
            medidaInfo.Medida.Descripcion,
            medidaInfo.Medida.Estado,
            medidaInfo.Medida.Activo,
            medidaInfo.Medida.FechaRegistroUtc,
            despachoOrigenResponse,
            destinos,
            procesosAutorizados,
            procesosRegistrados,
            procesosPendientes,
            procesosEnviados,
            Math.Max(0, procesosAutorizados - procesosRegistrados));
    }

    // Carga los nombres de los catálogos maestros asociados al despacho.
    private async Task<DespachoProcesoResponse> ConstruirDespachoProcesoAsync(
        Despacho despacho,
        CancellationToken tokenCancelacion)
    {
        var municipioNombre = await _contexto.MaestraMunicipios
            .AsNoTracking()
            .Where(municipio => municipio.Id == despacho.MunicipioId)
            .Select(municipio => municipio.Nombre)
            .SingleAsync(tokenCancelacion);

        var jurisdiccionNombre = await _contexto.MaestraJurisdicciones
            .AsNoTracking()
            .Where(jurisdiccion => jurisdiccion.Id == despacho.JurisdiccionId)
            .Select(jurisdiccion => jurisdiccion.Nombre)
            .SingleAsync(tokenCancelacion);

        string? distritoNombre = null;
        if (despacho.DistritoId is Guid distritoId)
        {
            distritoNombre = await _contexto.MaestraDistritos
                .AsNoTracking()
                .Where(distrito => distrito.Id == distritoId)
                .Select(distrito => distrito.Nombre)
                .SingleOrDefaultAsync(tokenCancelacion);
        }

        string? circuitoNombre = null;
        if (despacho.CircuitoId is Guid circuitoId)
        {
            circuitoNombre = await _contexto.MaestraCircuitos
                .AsNoTracking()
                .Where(circuito => circuito.Id == circuitoId)
                .Select(circuito => circuito.Nombre)
                .SingleOrDefaultAsync(tokenCancelacion);
        }

        string? especialidadNombre = null;
        if (despacho.EspecialidadId is Guid especialidadId)
        {
            especialidadNombre = await _contexto.MaestraEspecialidades
                .AsNoTracking()
                .Where(especialidad => especialidad.Id == especialidadId)
                .Select(especialidad => especialidad.Nombre)
                .SingleOrDefaultAsync(tokenCancelacion);
        }

        string? subEspecialidadNombre = null;
        if (despacho.SubEspecialidadId is Guid subEspecialidadId)
        {
            subEspecialidadNombre = await _contexto.MaestraSubEspecialidades
                .AsNoTracking()
                .Where(subEspecialidad => subEspecialidad.Id == subEspecialidadId)
                .Select(subEspecialidad => subEspecialidad.Nombre)
                .SingleOrDefaultAsync(tokenCancelacion);
        }

        return new DespachoProcesoResponse(
            despacho.Id,
            despacho.Codigo,
            despacho.Nombre,
            despacho.EsDescongestion,
            despacho.Estado,
            despacho.Promiscuo,
            despacho.Direccion,
            despacho.Correo,
            despacho.MunicipioId,
            municipioNombre,
            despacho.JurisdiccionId,
            jurisdiccionNombre,
            despacho.DistritoId,
            distritoNombre,
            despacho.CircuitoId,
            circuitoNombre,
            despacho.EspecialidadId,
            especialidadNombre,
            despacho.SubEspecialidadId,
            subEspecialidadNombre);
    }

    // Valida el usuario, la medida, la asignación y la distribución antes de una operación.
    private async Task<ContextoOrigen> ObtenerContextoOrigenAsync(
        Guid usuarioId,
        Guid medidaId,
        Guid despachoOrigenId,
        Guid distribucionId,
        bool exigirDisponible,
        CancellationToken tokenCancelacion)
    {
        if (!await UsuarioActivoAsync(usuarioId, tokenCancelacion))
        {
            return new ContextoOrigen(EstadoOperacionProceso.UsuarioNoEncontrado, null, null, null);
        }

        var medida = await _contexto.MedidasDescongestion
            .AsNoTracking()
            .SingleOrDefaultAsync(medidaActual => medidaActual.Id == medidaId, tokenCancelacion);

        if (medida is null)
        {
            return new ContextoOrigen(EstadoOperacionProceso.MedidaNoEncontrada, null, null, null);
        }

        if (exigirDisponible && !EstaDisponible(medida))
        {
            return new ContextoOrigen(EstadoOperacionProceso.MedidaNoDisponible, null, null, null);
        }

        if (!await TieneAsignacionAsync(
            usuarioId,
            despachoOrigenId,
            medida.ConsejoSeccionalId,
            tokenCancelacion))
        {
            return new ContextoOrigen(EstadoOperacionProceso.UsuarioSinAsignacion, null, null, null);
        }

        var distribucion = await _contexto.MedidasDistribuciones
            .AsNoTracking()
            .SingleOrDefaultAsync(distribucionActual => distribucionActual.Id == distribucionId
                && distribucionActual.MedidaId == medidaId, tokenCancelacion);

        if (distribucion is null || distribucion.DespachoOrigenId != despachoOrigenId)
        {
            return new ContextoOrigen(EstadoOperacionProceso.DistribucionNoValida, null, null, null);
        }

        var despachoDestino = await _contexto.Despachos
            .AsNoTracking()
            .SingleOrDefaultAsync(despacho => despacho.Id == distribucion.DespachoDestinoId, tokenCancelacion);

        if (despachoDestino is null)
        {
            return new ContextoOrigen(EstadoOperacionProceso.DistribucionNoValida, null, null, null);
        }

        return new ContextoOrigen(EstadoOperacionProceso.Ok, medida, distribucion, despachoDestino);
    }

    // Valida y normaliza los datos del proceso y sus partes.
    private static DatosProcesoValidados? ValidarDatosProceso(ProcesoDatosRequest solicitud)
    {
        var codigo = solicitud.Codigo?.Trim() ?? string.Empty;
        if (!Regex.IsMatch(codigo, @"^\d{23}$"))
        {
            return null;
        }

        var estadoProceso = solicitud.EstadoProceso?.Trim() ?? string.Empty;
        if (!EstadosProcesoDescongestion.Todos.Contains(estadoProceso))
        {
            return null;
        }

        if (solicitud.FechaUltimaActuacion == default
            || solicitud.FechaUltimaActuacion > DateOnly.FromDateTime(DateTime.UtcNow))
        {
            return null;
        }

        var link = NormalizarTextoOpcional(solicitud.LinkProceso);
        if (link is not null
            && (link.Length > 500
                || !Uri.TryCreate(link, UriKind.Absolute, out var uri)
                || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)))
        {
            return null;
        }

        var observaciones = NormalizarTextoOpcional(solicitud.Observaciones);
        if (observaciones is not null && observaciones.Length > 1000)
        {
            return null;
        }

        var partes = new List<ParteNormalizada>();
        if (!AgregarPartes(partes, solicitud.Demandantes, RolesParteProceso.Demandante))
        {
            return null;
        }

        if (!AgregarPartes(partes, solicitud.Demandados, RolesParteProceso.Demandado))
        {
            return null;
        }

        return new DatosProcesoValidados(codigo, estadoProceso, solicitud.FechaUltimaActuacion, link, observaciones, partes);
    }

    // Valida las partes de un rol y las agrega a la lista normalizada.
    private static bool AgregarPartes(
        List<ParteNormalizada> partes,
        IReadOnlyList<ParteProcesoRequest> solicitudPartes,
        string rol)
    {
        if (solicitudPartes.Count == 0)
        {
            return false;
        }

        for (var indice = 0; indice < solicitudPartes.Count; indice++)
        {
            var parte = solicitudPartes[indice];
            var tipoPersona = parte.TipoPersona?.Trim() ?? string.Empty;
            if (!TiposPersonaProceso.Todos.Contains(tipoPersona))
            {
                return false;
            }

            var correo = parte.CorreoElectronico?.Trim() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(correo)
                || correo.Length > 254
                || !new EmailAddressAttribute().IsValid(correo))
            {
                return false;
            }

            if (tipoPersona == TiposPersonaProceso.Natural)
            {
                var primerNombre = NormalizarTextoOpcional(parte.PrimerNombre);
                var primerApellido = NormalizarTextoOpcional(parte.PrimerApellido);
                if (primerNombre is null
                    || primerApellido is null
                    || primerNombre.Length > 80
                    || primerApellido.Length > 80)
                {
                    return false;
                }

                var segundoNombre = NormalizarTextoOpcional(parte.SegundoNombre);
                var segundoApellido = NormalizarTextoOpcional(parte.SegundoApellido);
                if ((segundoNombre?.Length > 80) || (segundoApellido?.Length > 80))
                {
                    return false;
                }

                partes.Add(new ParteNormalizada(
                    rol,
                    indice,
                    tipoPersona,
                    primerNombre,
                    segundoNombre,
                    primerApellido,
                    segundoApellido,
                    null,
                    correo));
                continue;
            }

            var razonSocial = NormalizarTextoOpcional(parte.RazonSocial);
            if (razonSocial is null || razonSocial.Length > 200)
            {
                return false;
            }

            partes.Add(new ParteNormalizada(
                rol,
                indice,
                tipoPersona,
                null,
                null,
                null,
                null,
                razonSocial,
                correo));
        }

        return true;
    }

    // Crea la entidad de una parte validada.
    private static ProcesoParte CrearParte(Guid procesoId, ParteNormalizada parte)
    {
        return new ProcesoParte(
            procesoId,
            parte.Orden,
            parte.Rol,
            parte.TipoPersona,
            parte.PrimerNombre,
            parte.SegundoNombre,
            parte.PrimerApellido,
            parte.SegundoApellido,
            parte.RazonSocial,
            parte.CorreoElectronico);
    }

    // Convierte el proceso y su destino en la respuesta del API.
    private static ProcesoResponse ConstruirProcesoResponse(
        ProcesoDescongestion proceso,
        Guid despachoDestinoId,
        string despachoDestinoCodigo,
        string despachoDestinoNombre)
    {
        var partes = proceso.Partes.OrderBy(parte => parte.Orden).ToList();

        return new ProcesoResponse(
            proceso.Id,
            proceso.MedidaId,
            proceso.DistribucionId,
            despachoDestinoId,
            despachoDestinoCodigo,
            despachoDestinoNombre,
            proceso.Codigo,
            proceso.EstadoProceso,
            proceso.FechaUltimaActuacion,
            proceso.LinkProceso,
            proceso.Observaciones,
            proceso.EstadoEnvio,
            proceso.FechaEnvioUtc,
            proceso.NotaEnvio,
            partes
                .Where(parte => parte.Rol == RolesParteProceso.Demandante)
                .Select(ConstruirParteResponse)
                .ToList(),
            partes
                .Where(parte => parte.Rol == RolesParteProceso.Demandado)
                .Select(ConstruirParteResponse)
                .ToList());
    }

    // Convierte una parte en la respuesta del API.
    private static ParteProcesoResponse ConstruirParteResponse(ProcesoParte parte)
    {
        var nombreCompleto = parte.TipoPersona == TiposPersonaProceso.Juridica
            ? parte.RazonSocial ?? string.Empty
            : ConstruirNombreCompleto(
                parte.PrimerNombre,
                parte.SegundoNombre,
                parte.PrimerApellido,
                parte.SegundoApellido);

        return new ParteProcesoResponse(
            parte.Id,
            parte.Rol,
            parte.TipoPersona,
            parte.PrimerNombre,
            parte.SegundoNombre,
            parte.PrimerApellido,
            parte.SegundoApellido,
            parte.RazonSocial,
            nombreCompleto,
            parte.CorreoElectronico);
    }

    // Convierte un proceso en los datos que se incluyen en el correo de notificación.
    private static ProcesoNotificado ConstruirProcesoNotificado(ProcesoDescongestion proceso)
    {
        var partes = proceso.Partes.OrderBy(parte => parte.Orden).ToList();

        return new ProcesoNotificado(
            proceso.Codigo,
            proceso.EstadoProceso,
            proceso.FechaUltimaActuacion,
            proceso.LinkProceso,
            proceso.Observaciones,
            partes
                .Where(parte => parte.Rol == RolesParteProceso.Demandante)
                .Select(ConstruirParteNotificada)
                .ToList(),
            partes
                .Where(parte => parte.Rol == RolesParteProceso.Demandado)
                .Select(ConstruirParteNotificada)
                .ToList());
    }

    // Convierte una parte en los datos que se incluyen en el correo.
    private static ParteNotificada ConstruirParteNotificada(ProcesoParte parte)
    {
        var nombre = parte.TipoPersona == TiposPersonaProceso.Juridica
            ? parte.RazonSocial ?? string.Empty
            : ConstruirNombreCompleto(
                parte.PrimerNombre,
                parte.SegundoNombre,
                parte.PrimerApellido,
                parte.SegundoApellido);

        return new ParteNotificada(nombre, parte.CorreoElectronico);
    }

    // Comprueba si el usuario está activo.
    private async Task<bool> UsuarioActivoAsync(Guid usuarioId, CancellationToken tokenCancelacion)
    {
        return await _contexto.Usuarios
            .AsNoTracking()
            .AnyAsync(usuario => usuario.Id == usuarioId && usuario.Activo, tokenCancelacion);
    }

    // Comprueba si el usuario tiene asignado el despacho origen y, si se indica, su consejo seccional.
    private async Task<bool> TieneAsignacionAsync(
        Guid usuarioId,
        Guid despachoOrigenId,
        Guid? consejoSeccionalId,
        CancellationToken tokenCancelacion)
    {
        return await _contexto.Usuarios
            .AsNoTracking()
            .AnyAsync(
                usuario => usuario.Id == usuarioId
                    && usuario.Activo
                    && usuario.DespachoId == despachoOrigenId
                    && (consejoSeccionalId == null
                        || usuario.ConsejoSeccionalId == consejoSeccionalId),
                tokenCancelacion);
    }

    // Comprueba si el código ya pertenece a otro proceso activo.
    private async Task<bool> ExisteCodigoActivoAsync(
        string codigo,
        Guid? idExcluido,
        CancellationToken tokenCancelacion)
    {
        return await _contexto.ProcesosDescongestion
            .AsNoTracking()
            .AnyAsync(
                proceso => proceso.Activo
                    && proceso.Codigo == codigo
                    && (idExcluido == null || proceso.Id != idExcluido.Value),
                tokenCancelacion);
    }

    // Una medida está disponible para registrar o enviar si está activa, notificada y no vencida.
    private static bool EstaDisponible(MedidaDescongestion medida)
    {
        return medida.Activo
            && medida.Estado == EstadoMedidaNotificada
            && medida.FechaFin >= DateOnly.FromDateTime(DateTime.UtcNow);
    }

    private static string ConstruirNombreCompleto(
        string? primerNombre,
        string? segundoNombre,
        string? primerApellido,
        string? segundoApellido)
    {
        return string.Join(
            " ",
            new[] { primerNombre, segundoNombre, primerApellido, segundoApellido }
                .Where(valor => !string.IsNullOrWhiteSpace(valor)));
    }

    private static string? NormalizarTextoOpcional(string? texto)
    {
        return string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();
    }

    private static bool EsViolacionDeIndiceUnico(DbUpdateException excepcion)
    {
        return excepcion.InnerException is SqlException { Number: 2601 or 2627 };
    }

    private static bool EsViolacionDeClaveForanea(DbUpdateException excepcion)
    {
        return excepcion.InnerException is SqlException { Number: 547 };
    }

    private sealed record ContextoOrigen(
        EstadoOperacionProceso Estado,
        MedidaDescongestion? Medida,
        MedidaDistribucion? Distribucion,
        Despacho? DespachoDestino);

    private sealed record DatosProcesoValidados(
        string Codigo,
        string EstadoProceso,
        DateOnly FechaUltimaActuacion,
        string? LinkProceso,
        string? Observaciones,
        IReadOnlyList<ParteNormalizada> Partes);

    private sealed record ParteNormalizada(
        string Rol,
        int Orden,
        string TipoPersona,
        string? PrimerNombre,
        string? SegundoNombre,
        string? PrimerApellido,
        string? SegundoApellido,
        string? RazonSocial,
        string CorreoElectronico);
}
