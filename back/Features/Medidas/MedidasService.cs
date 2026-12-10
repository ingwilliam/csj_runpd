using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Runpd.Api.Features.Autenticacion.Correo;
using Runpd.Api.Features.Medidas.Contracts;
using Runpd.Api.Features.Procesos;
using Runpd.Api.Features.Roles;
using Runpd.Api.Infrastructure.Persistence;

namespace Runpd.Api.Features.Medidas;

/// <summary>
/// Ejecuta las operaciones de administración de medidas de descongestión.
/// </summary>
public sealed class MedidasService
{
    // Índice único que impide repetir el acuerdo dentro de un mismo consejo seccional.
    private const string IndiceAcuerdo = "UX_MedidasDescongestion_Acuerdo";
    private const string EstadoCreada = "Creada";
    private const string EstadoNotificada = "Notificada";
    private const string EstadoInactiva = "Inactiva";

    private readonly RunpdDbContext _contexto;
    private readonly AlmacenArchivosMedida _almacenArchivos;
    private readonly IServicioCorreo _servicioCorreo;

    /// <summary>
    /// Inicializa el servicio de medidas.
    /// </summary>
    /// <param name="contexto">Contexto de acceso a la base de datos.</param>
    /// <param name="almacenArchivos">Almacén que valida y guarda los archivos de las medidas.</param>
    /// <param name="servicioCorreo">Servicio para enviar correos de notificación.</param>
    public MedidasService(RunpdDbContext contexto, AlmacenArchivosMedida almacenArchivos, IServicioCorreo servicioCorreo)
    {
        _contexto = contexto;
        _almacenArchivos = almacenArchivos;
        _servicioCorreo = servicioCorreo;
    }

    /// <summary>
    /// Obtiene los despachos activos y los administradores de despacho del consejo seccional del usuario.
    /// Solo se listan los del mismo consejo, para que la medida no mezcle consejos.
    /// </summary>
    /// <param name="usuarioId">Usuario autenticado que va a registrar la medida.</param>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    /// <returns>Las opciones, o <see langword="null"/> si el usuario no existe, está inactivo o no tiene consejo.</returns>
    public async Task<OpcionesMedidaResponse?> ObtenerOpcionesAsync(
        Guid usuarioId,
        CancellationToken tokenCancelacion)
    {
        // Paso 1: el consejo del usuario acota todas las opciones.
        if (await ObtenerConsejoUsuarioAsync(usuarioId, tokenCancelacion) is not Guid consejo)
        {
            return null;
        }

        // Paso 2: los despachos pertenecen al consejo a través de su municipio.
        var despachos = await (
            from despacho in _contexto.Despachos.AsNoTracking()
            join municipio in _contexto.MaestraMunicipios.AsNoTracking()
                on despacho.MunicipioId equals municipio.Id
            where despacho.Activo && municipio.ConsejoSeccionalId == consejo
            orderby despacho.Codigo
            select new OpcionDespachoMedida(despacho.Id, despacho.Codigo, despacho.Nombre))
            .ToListAsync(tokenCancelacion);

        // Paso 3: solo se ofrecen usuarios activos con rol de Administrador del Despacho del mismo consejo.
        var usuarios = await _contexto.Usuarios
            .AsNoTracking()
            .Where(usuario => usuario.Activo
                && usuario.ConsejoSeccionalId == consejo
                && usuario.Roles.Any(asignacion => asignacion.Rol.Nombre == RolesConocidos.AdministradorDespacho))
            .OrderBy(usuario => usuario.PrimerApellido)
            .ThenBy(usuario => usuario.PrimerNombre)
            .Select(usuario => new OpcionUsuarioMedida(
                usuario.Id,
                usuario.PrimerNombre,
                usuario.SegundoNombre,
                usuario.PrimerApellido,
                usuario.SegundoApellido,
                usuario.CorreoElectronico))
            .ToListAsync(tokenCancelacion);

        return new OpcionesMedidaResponse(despachos, usuarios);
    }

    /// <summary>
    /// Obtiene una página de medidas. Sin <paramref name="verTodosLosConsejos"/> solo se listan las del consejo del usuario.
    /// </summary>
    /// <param name="usuarioId">Usuario autenticado.</param>
    /// <param name="verTodosLosConsejos">Si es <see langword="true"/>, se listan las medidas de todos los consejos.</param>
    /// <param name="consulta">Página, tamaño y búsqueda por número de acuerdo.</param>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    /// <returns>La página de medidas, o <see langword="null"/> si el usuario necesita consejo y no tiene.</returns>
    public async Task<MedidasPaginadasResponse?> ObtenerPaginadasAsync(
        Guid usuarioId,
        bool verTodosLosConsejos,
        ListarMedidasQuery consulta,
        CancellationToken tokenCancelacion)
    {
        // Paso 1: acotar por consejo cuando el usuario no ve todos los consejos.
        var medidas = _contexto.MedidasDescongestion.AsNoTracking();
        if (!verTodosLosConsejos)
        {
            if (await ObtenerConsejoUsuarioAsync(usuarioId, tokenCancelacion) is not Guid consejo)
            {
                return null;
            }

            medidas = medidas.Where(medida => medida.ConsejoSeccionalId == consejo);
        }

        // Paso 2: contar los totales por estado sobre el consejo visible, sin aplicar búsqueda ni filtro.
        var totalMedidas = await medidas.CountAsync(tokenCancelacion);
        var totalCreadas = await medidas.CountAsync(
            medida => medida.Estado == EstadoCreada,
            tokenCancelacion);
        var totalNotificadas = await medidas.CountAsync(
            medida => medida.Estado == EstadoNotificada,
            tokenCancelacion);
        var totalInactivas = await medidas.CountAsync(
            medida => !medida.Activo,
            tokenCancelacion);

        // Paso 3: aplicar el filtro de estado seleccionado.
        medidas = consulta.Estado switch
        {
            EstadoMedidaFiltro.Creadas => medidas.Where(medida => medida.Estado == EstadoCreada),
            EstadoMedidaFiltro.Notificadas => medidas.Where(medida => medida.Estado == EstadoNotificada),
            EstadoMedidaFiltro.Inactivas => medidas.Where(medida => !medida.Activo),
            _ => medidas
        };

        // Paso 4: buscar por número de acuerdo.
        var busqueda = consulta.Busqueda?.Trim();
        if (!string.IsNullOrEmpty(busqueda))
        {
            medidas = medidas.Where(medida => medida.AcuerdoNumero.Contains(busqueda));
        }

        // Paso 5: contar el resultado filtrado y obtener la página, ordenada por registro más reciente.
        var total = await medidas.CountAsync(tokenCancelacion);
        var totalPaginas = total == 0 ? 0 : (int)Math.Ceiling(total / (double)consulta.Tamano);

        var items = await medidas
            .Join(
                _contexto.MaestraConsejosSeccionales.AsNoTracking(),
                medida => medida.ConsejoSeccionalId,
                consejo => consejo.Id,
                (medida, consejo) => new { Medida = medida, ConsejoNombre = consejo.Nombre })
            .OrderByDescending(fila => fila.Medida.FechaRegistroUtc)
            .ThenBy(fila => fila.Medida.Id)
            .Skip((consulta.Pagina - 1) * consulta.Tamano)
            .Take(consulta.Tamano)
            .Select(fila => new MedidaResumenResponse(
                fila.Medida.Id,
                fila.ConsejoNombre,
                fila.Medida.AcuerdoNumero,
                fila.Medida.AcuerdoAnio,
                fila.Medida.FechaInicio,
                fila.Medida.FechaFin,
                fila.Medida.Descripcion,
                fila.Medida.ResolucionNumero,
                fila.Medida.ResolucionAnio,
                _contexto.MedidasDistribuciones.Count(distribucion => distribucion.MedidaId == fila.Medida.Id),
                fila.Medida.FechaRegistroUtc,
                fila.Medida.Estado,
                fila.Medida.Activo))
            .ToListAsync(tokenCancelacion);

        var totalActivas = await medidas.CountAsync(
            medida => medida.Activo,
            tokenCancelacion);

        return new MedidasPaginadasResponse(
            items,
            consulta.Pagina,
            consulta.Tamano,
            total,
            totalPaginas,
            totalMedidas,
            totalCreadas,
            totalNotificadas,
            totalActivas,
            totalInactivas);

    }

    /// <summary>
    /// Obtiene el detalle de una medida con sus distribuciones y administradores.
    /// </summary>
    /// <param name="usuarioId">Usuario autenticado.</param>
    /// <param name="verTodosLosConsejos">Si es <see langword="true"/>, se puede consultar una medida de cualquier consejo.</param>
    /// <param name="id">Identificador de la medida.</param>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    /// <returns>El detalle, o <see langword="null"/> si no existe, es de otro consejo o el usuario no tiene consejo.</returns>
    public async Task<MedidaDetalleResponse?> ObtenerDetalleAsync(
        Guid usuarioId,
        bool verTodosLosConsejos,
        Guid id,
        CancellationToken tokenCancelacion)
    {
        // Paso 1: la medida debe existir y, si aplica, pertenecer al consejo del usuario.
        var consulta = _contexto.MedidasDescongestion.AsNoTracking().Where(medida => medida.Id == id);
        if (!verTodosLosConsejos)
        {
            if (await ObtenerConsejoUsuarioAsync(usuarioId, tokenCancelacion) is not Guid consejo)
            {
                return null;
            }

            consulta = consulta.Where(medida => medida.ConsejoSeccionalId == consejo);
        }

        var medida = await consulta.SingleOrDefaultAsync(tokenCancelacion);
        if (medida is null)
        {
            return null;
        }

        var consejoNombre = await _contexto.MaestraConsejosSeccionales
            .AsNoTracking()
            .Where(consejo => consejo.Id == medida.ConsejoSeccionalId)
            .Select(consejo => consejo.Nombre)
            .SingleAsync(tokenCancelacion);

        // Paso 2: cargar las filas hijas como entidades, sin proyecciones complejas.
        var distribucionesEntidad = await _contexto.MedidasDistribuciones
            .AsNoTracking()
            .Where(distribucion => distribucion.MedidaId == id)
            .ToListAsync(tokenCancelacion);

        var administradoresEntidad = await _contexto.MedidasAdministradores
            .AsNoTracking()
            .Where(administrador => administrador.MedidaId == id)
            .ToListAsync(tokenCancelacion);

        // Paso 3: cargar los despachos y usuarios referenciados, y armar la respuesta en memoria.
        var idsDespachos = distribucionesEntidad
            .SelectMany(distribucion => new[] { distribucion.DespachoOrigenId, distribucion.DespachoDestinoId })
            .Concat(administradoresEntidad.Select(administrador => administrador.DespachoId))
            .Distinct()
            .ToList();

        var despachos = await _contexto.Despachos
            .AsNoTracking()
            .Where(despacho => idsDespachos.Contains(despacho.Id))
            .ToDictionaryAsync(despacho => despacho.Id, tokenCancelacion);

        var idsUsuarios = administradoresEntidad.Select(administrador => administrador.UsuarioId).Distinct().ToList();
        var usuarios = await _contexto.Usuarios
            .AsNoTracking()
            .Where(usuario => idsUsuarios.Contains(usuario.Id))
            .ToDictionaryAsync(usuario => usuario.Id, tokenCancelacion);

        var distribuciones = distribucionesEntidad
            .Select(distribucion => new DistribucionMedidaResponse(
                distribucion.DespachoOrigenId,
                despachos[distribucion.DespachoOrigenId].Codigo,
                despachos[distribucion.DespachoOrigenId].Nombre,
                distribucion.DespachoDestinoId,
                despachos[distribucion.DespachoDestinoId].Codigo,
                despachos[distribucion.DespachoDestinoId].Nombre,
                distribucion.ProcesosAutorizados))
            .OrderBy(distribucion => distribucion.DespachoOrigenCodigo)
            .ToList();

        var administradores = administradoresEntidad
            .Select(administrador => new AdministradorMedidaResponse(
                administrador.DespachoId,
                despachos[administrador.DespachoId].Codigo,
                despachos[administrador.DespachoId].Nombre,
                usuarios[administrador.UsuarioId].PrimerNombre,
                usuarios[administrador.UsuarioId].SegundoNombre,
                usuarios[administrador.UsuarioId].PrimerApellido,
                usuarios[administrador.UsuarioId].SegundoApellido,
                usuarios[administrador.UsuarioId].CorreoElectronico,
                administrador.UsuarioId))
            .OrderBy(administrador => administrador.DespachoCodigo)
            .ToList();

        return new MedidaDetalleResponse(
            medida.Id,
            medida.ConsejoSeccionalId,
            consejoNombre,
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
            medida.Estado,
            medida.Activo,
            distribuciones,
            administradores);
    }

    /// <summary>
    /// Actualiza una medida del consejo del usuario: datos, archivos opcionales, distribuciones y administradores.
    /// Un archivo que no se envía conserva el actual. No se edita una medida anulada.
    /// </summary>
    /// <param name="usuarioId">Usuario autenticado.</param>
    /// <param name="id">Identificador de la medida.</param>
    /// <param name="solicitud">Nuevos datos, archivos opcionales, distribuciones y administradores.</param>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    /// <returns>El resultado con la medida actualizada o el motivo del rechazo.</returns>
    public async Task<ResultadoMedida> ActualizarAsync(
        Guid usuarioId,
        Guid id,
        ActualizarMedidaRequest solicitud,
        CancellationToken tokenCancelacion)
    {
        // Paso 1: localizar la medida dentro del consejo del usuario.
        var medida = await BuscarMedidaDelConsejoAsync(usuarioId, id, tokenCancelacion);
        if (medida.Estado is not null)
        {
            return medida.Estado;
        }

        var entidad = medida.Medida!;
        if (!entidad.Activo)
        {
            return new ResultadoMedida(EstadoOperacionMedida.MedidaAnulada, null);
        }

        // Paso 2: validar las reglas de negocio antes de guardar archivos en disco.
        if (solicitud.FechaFin <= solicitud.FechaInicio)
        {
            return new ResultadoMedida(EstadoOperacionMedida.FechasInvalidas, null);
        }

        if (solicitud.Distribuciones.Any(distribucion => distribucion.DespachoOrigenId == distribucion.DespachoDestinoId))
        {
            return new ResultadoMedida(EstadoOperacionMedida.DistribucionInvalida, null);
        }

        if (!ArchivosOpcionalesValidos(solicitud))
        {
            return new ResultadoMedida(EstadoOperacionMedida.ArchivoInvalido, null);
        }

        if (!AdministradoresCorrespondenADistribucion(solicitud))
        {
            return new ResultadoMedida(EstadoOperacionMedida.AdministradoresInvalidos, null);
        }

        // Una medida con procesos registrados conserva su plan de distribución y sus administradores.
        var tieneProcesos = await TieneProcesosAsync(entidad.Id, tokenCancelacion);
        if (tieneProcesos && !await PlanDistribucionSinCambiosAsync(entidad.Id, solicitud, tokenCancelacion))
        {
            return new ResultadoMedida(EstadoOperacionMedida.MedidaConProcesos, null);
        }

        // Paso 3: guardar los archivos nuevos. Si algo falla, se eliminan para no dejar huérfanos.
        var archivosNuevos = new List<string>();
        var archivoAcuerdoAnterior = entidad.AcuerdoArchivo;
        var archivoResolucionAnterior = entidad.ResolucionArchivo;
        string? nuevoAcuerdo = null;
        string? nuevaResolucion = null;

        try
        {
            if (solicitud.AcuerdoArchivo is not null)
            {
                nuevoAcuerdo = await _almacenArchivos.GuardarAsync(solicitud.AcuerdoArchivo, tokenCancelacion);
                archivosNuevos.Add(nuevoAcuerdo);
            }

            if (solicitud.ResolucionArchivo is not null)
            {
                nuevaResolucion = await _almacenArchivos.GuardarAsync(solicitud.ResolucionArchivo, tokenCancelacion);
                archivosNuevos.Add(nuevaResolucion);
            }

            entidad.Actualizar(
                solicitud.AcuerdoNumero.Trim(),
                solicitud.AcuerdoAnio,
                solicitud.FechaInicio,
                solicitud.FechaFin,
                NormalizarTextoOpcional(solicitud.Descripcion),
                NormalizarTextoOpcional(solicitud.ResolucionNumero),
                solicitud.ResolucionAnio,
                nuevoAcuerdo,
                nuevaResolucion);

            if (!tieneProcesos)
            {
                await ReemplazarHijosAsync(entidad.Id, solicitud, tokenCancelacion);
            }

            await _contexto.SaveChangesAsync(tokenCancelacion);
        }
        catch (DbUpdateException excepcion) when (EsViolacionDeIndiceUnico(excepcion))
        {
            _almacenArchivos.Eliminar(archivosNuevos);

            var estado = EsViolacionDeIndice(excepcion, IndiceAcuerdo)
                ? EstadoOperacionMedida.AcuerdoDuplicado
                : EstadoOperacionMedida.RegistroDuplicado;

            return new ResultadoMedida(estado, null);
        }
        catch (DbUpdateException excepcion) when (EsViolacionDeClaveForanea(excepcion))
        {
            _almacenArchivos.Eliminar(archivosNuevos);
            return new ResultadoMedida(EstadoOperacionMedida.RelacionInvalida, null);
        }
        catch
        {
            _almacenArchivos.Eliminar(archivosNuevos);
            throw;
        }

        // Paso 4: eliminar del disco los archivos que fueron reemplazados.
        if (nuevoAcuerdo is not null)
        {
            _almacenArchivos.Eliminar([archivoAcuerdoAnterior]);
        }

        if (nuevaResolucion is not null && archivoResolucionAnterior is not null)
        {
            _almacenArchivos.Eliminar([archivoResolucionAnterior]);
        }

        return new ResultadoMedida(EstadoOperacionMedida.Ok, entidad);
    }

    // Indica si la medida tiene procesos registrados que dependen de sus distribuciones.
    // Se incluyen los eliminados lógicamente porque conservan la referencia a la distribución.
    private async Task<bool> TieneProcesosAsync(Guid medidaId, CancellationToken tokenCancelacion)
    {
        return await _contexto.ProcesosDescongestion
            .AnyAsync(proceso => proceso.MedidaId == medidaId, tokenCancelacion);
    }

    // Comprueba si el plan solicitado es idéntico al actual, para permitir cambios de datos sin romper procesos.
    private async Task<bool> PlanDistribucionSinCambiosAsync(
        Guid medidaId,
        MedidaRequest solicitud,
        CancellationToken tokenCancelacion)
    {
        var distribucionesActuales = await _contexto.MedidasDistribuciones
            .AsNoTracking()
            .Where(distribucion => distribucion.MedidaId == medidaId)
            .Select(distribucion => new
            {
                distribucion.DespachoOrigenId,
                distribucion.DespachoDestinoId,
                distribucion.ProcesosAutorizados
            })
            .ToListAsync(tokenCancelacion);

        var distribucionesSolicitadas = solicitud.Distribuciones
            .Select(distribucion => new
            {
                distribucion.DespachoOrigenId,
                distribucion.DespachoDestinoId,
                distribucion.ProcesosAutorizados
            })
            .ToList();

        if (distribucionesActuales.Count != distribucionesSolicitadas.Count)
        {
            return false;
        }

        var actuales = distribucionesActuales
            .Select(distribucion => (
                distribucion.DespachoOrigenId,
                distribucion.DespachoDestinoId,
                distribucion.ProcesosAutorizados))
            .ToHashSet();

        var solicitadas = distribucionesSolicitadas
            .Select(distribucion => (
                distribucion.DespachoOrigenId,
                distribucion.DespachoDestinoId,
                distribucion.ProcesosAutorizados))
            .ToHashSet();

        if (!actuales.SetEquals(solicitadas))
        {
            return false;
        }

        var administradoresActuales = await _contexto.MedidasAdministradores
            .AsNoTracking()
            .Where(administrador => administrador.MedidaId == medidaId)
            .Select(administrador => new { administrador.DespachoId, administrador.UsuarioId })
            .ToListAsync(tokenCancelacion);

        var administradoresSolicitados = solicitud.Administradores
            .Select(administrador => new { administrador.DespachoId, administrador.UsuarioId })
            .ToList();

        if (administradoresActuales.Count != administradoresSolicitados.Count)
        {
            return false;
        }

        var administradoresActualesSet = administradoresActuales
            .Select(administrador => (administrador.DespachoId, administrador.UsuarioId))
            .ToHashSet();

        var administradoresSolicitadosSet = administradoresSolicitados
            .Select(administrador => (administrador.DespachoId, administrador.UsuarioId))
            .ToHashSet();

        return administradoresActualesSet.SetEquals(administradoresSolicitadosSet);
    }

    // Reemplaza las distribuciones y administradores de la medida con los recibidos.
    private async Task ReemplazarHijosAsync(
        Guid medidaId,
        MedidaRequest solicitud,
        CancellationToken tokenCancelacion)
    {
        var distribucionesActuales = await _contexto.MedidasDistribuciones
            .Where(distribucion => distribucion.MedidaId == medidaId)
            .ToListAsync(tokenCancelacion);

        var administradoresActuales = await _contexto.MedidasAdministradores
            .Where(administrador => administrador.MedidaId == medidaId)
            .ToListAsync(tokenCancelacion);

        _contexto.MedidasDistribuciones.RemoveRange(distribucionesActuales);
        _contexto.MedidasAdministradores.RemoveRange(administradoresActuales);

        _contexto.MedidasDistribuciones.AddRange(solicitud.Distribuciones.Select(distribucion =>
            new MedidaDistribucion(
                medidaId,
                distribucion.DespachoOrigenId,
                distribucion.DespachoDestinoId,
                distribucion.ProcesosAutorizados)));

        _contexto.MedidasAdministradores.AddRange(solicitud.Administradores.Select(administrador =>
            new MedidaAdministrador(medidaId, administrador.DespachoId, administrador.UsuarioId)));
    }

    // En una actualización el acuerdo es opcional, pero cualquier archivo enviado debe ser válido.
    private static bool ArchivosOpcionalesValidos(MedidaRequest solicitud)
    {
        if (solicitud.AcuerdoArchivo is not null && !AlmacenArchivosMedida.EsArchivoValido(solicitud.AcuerdoArchivo))
        {
            return false;
        }

        return solicitud.ResolucionArchivo is null
            || AlmacenArchivosMedida.EsArchivoValido(solicitud.ResolucionArchivo);
    }

    /// <summary>
    /// Obtiene el archivo del acuerdo o de la resolución para descargarlo, validando el acceso al consejo.
    /// </summary>
    /// <param name="usuarioId">Usuario autenticado.</param>
    /// <param name="verTodosLosConsejos">Si es <see langword="true"/>, se puede descargar de cualquier consejo.</param>
    /// <param name="id">Identificador de la medida.</param>
    /// <param name="tipo">Tipo de archivo: <c>acuerdo</c> o <c>resolucion</c>.</param>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    /// <returns>El archivo, o <see langword="null"/> si la medida, el archivo o el acceso no son válidos.</returns>
    public async Task<ArchivoMedida?> ObtenerArchivoAsync(
        Guid usuarioId,
        bool verTodosLosConsejos,
        Guid id,
        string tipo,
        CancellationToken tokenCancelacion)
    {
        // Paso 1: la medida debe existir y, si aplica, pertenecer al consejo del usuario.
        var consulta = _contexto.MedidasDescongestion.AsNoTracking().Where(medida => medida.Id == id);
        if (!verTodosLosConsejos)
        {
            if (await ObtenerConsejoUsuarioAsync(usuarioId, tokenCancelacion) is not Guid consejo)
            {
                return null;
            }

            consulta = consulta.Where(medida => medida.ConsejoSeccionalId == consejo);
        }

        var medida = await consulta.SingleOrDefaultAsync(tokenCancelacion);
        if (medida is null)
        {
            return null;
        }

        // Paso 2: elegir el archivo según el tipo solicitado.
        var (nombreGuardado, nombreBase) = tipo.ToLowerInvariant() switch
        {
            "acuerdo" => (medida.AcuerdoArchivo, $"Acuerdo-{medida.AcuerdoNumero}-{medida.AcuerdoAnio}"),
            "resolucion" => (
                medida.ResolucionArchivo,
                $"Resolucion-{medida.ResolucionNumero}-{medida.ResolucionAnio}"),
            _ => ((string?)null, (string?)null)
        };

        if (string.IsNullOrWhiteSpace(nombreGuardado) || nombreBase is null || !_almacenArchivos.Existe(nombreGuardado))
        {
            return null;
        }

        // Paso 3: armar el nombre de descarga con la extensión original y sin caracteres inválidos.
        var extension = Path.GetExtension(nombreGuardado);
        var nombreDescarga = SanearNombreArchivo($"{nombreBase}{extension}");

        return new ArchivoMedida(
            _almacenArchivos.ObtenerRutaCompleta(nombreGuardado),
            nombreDescarga,
            AlmacenArchivosMedida.ObtenerTipoContenido(nombreGuardado));
    }

    // Quita los caracteres que no son válidos en un nombre de archivo.
    private static string SanearNombreArchivo(string nombre)
    {
        var caracteresInvalidos = Path.GetInvalidFileNameChars();
        return new string(nombre.Select(caracter => caracteresInvalidos.Contains(caracter) ? '-' : caracter).ToArray());
    }

    /// <summary>
    /// Activa o inactiva una medida del consejo del usuario sin eliminar su registro.
    /// </summary>
    /// <param name="usuarioId">Usuario autenticado.</param>
    /// <param name="id">Identificador de la medida.</param>
    /// <param name="activo">Nuevo estado activo: <see langword="true"/> para activar, <see langword="false"/> para inactivar.</param>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    /// <returns>El resultado con la medida actualizada o el motivo del rechazo.</returns>
    public async Task<ResultadoMedida> CambiarActivoAsync(Guid usuarioId, Guid id, bool activo, CancellationToken tokenCancelacion)
    {
        // Paso 1: localizar la medida dentro del consejo del usuario.
        var medida = await BuscarMedidaDelConsejoAsync(usuarioId, id, tokenCancelacion);
        if (medida.Estado is not null)
        {
            return medida.Estado;
        }

        var entidad = medida.Medida!;
        entidad.CambiarActivo(activo);
        await _contexto.SaveChangesAsync(tokenCancelacion);

        return new ResultadoMedida(EstadoOperacionMedida.Ok, entidad);
    }

    /// <summary>
    /// Notifica una medida de descongestión enviando un correo a cada despacho involucrado
    /// con su participación en el plan de distribución. Cambia el estado de la medida a "Notificada".
    /// </summary>
    /// <param name="usuarioId">Usuario autenticado.</param>
    /// <param name="id">Identificador de la medida.</param>
    /// <param name="reenvio">Indica si es un reenvío de la notificación.</param>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    /// <returns>El resultado con la medida notificada o el motivo del rechazo.</returns>
    public async Task<ResultadoMedida> NotificarAsync(
        Guid usuarioId,
        Guid id,
        bool reenvio,
        CancellationToken tokenCancelacion)
    {
        // Paso 1: localizar la medida dentro del consejo del usuario.
        var medida = await BuscarMedidaDelConsejoAsync(usuarioId, id, tokenCancelacion);
        if (medida.Estado is not null)
        {
            return medida.Estado;
        }

        var entidad = medida.Medida!;
        if (entidad.Estado != EstadoCreada)
        {
            return new ResultadoMedida(EstadoOperacionMedida.MedidaNotificada, null);
        }

        // Paso 2: cargar distribuciones, administradores, despachos y usuarios de la medida.
        var distribuciones = await _contexto.MedidasDistribuciones
            .AsNoTracking()
            .Where(distribucion => distribucion.MedidaId == id)
            .ToListAsync(tokenCancelacion);

        var administradores = await _contexto.MedidasAdministradores
            .AsNoTracking()
            .Where(administrador => administrador.MedidaId == id)
            .ToListAsync(tokenCancelacion);

        var idsDespachos = distribuciones
            .SelectMany(d => new[] { d.DespachoOrigenId, d.DespachoDestinoId })
            .Concat(administradores.Select(a => a.DespachoId))
            .Distinct()
            .ToList();

        var despachos = await _contexto.Despachos
            .AsNoTracking()
            .Where(d => idsDespachos.Contains(d.Id))
            .ToDictionaryAsync(d => d.Id, tokenCancelacion);

        var idsUsuarios = administradores.Select(a => a.UsuarioId).Distinct().ToList();
        var usuarios = await _contexto.Usuarios
            .AsNoTracking()
            .Where(u => idsUsuarios.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, tokenCancelacion);

        // Paso 3: obtener el nombre del consejo seccional.
        var consejoNombre = await _contexto.MaestraConsejosSeccionales
            .AsNoTracking()
            .Where(c => c.Id == entidad.ConsejoSeccionalId)
            .Select(c => c.Nombre)
            .SingleAsync(tokenCancelacion);

        // Paso 4: agrupar por despacho para armar la participación de cada uno.
        var despachosInvolucrados = idsDespachos
            .Select(despachoId =>
            {
                var despacho = despachos[despachoId];
                var envia = distribuciones
                    .Where(d => d.DespachoOrigenId == despachoId)
                    .Select(d => new TrasladoDespacho(
                        despachos[d.DespachoDestinoId].Nombre,
                        d.ProcesosAutorizados))
                    .ToList();
                var recibe = distribuciones
                    .Where(d => d.DespachoDestinoId == despachoId)
                    .Select(d => new TrasladoDespacho(
                        despachos[d.DespachoOrigenId].Nombre,
                        d.ProcesosAutorizados))
                    .ToList();

                // Buscar el administrador de este despacho.
                var admin = administradores.FirstOrDefault(a => a.DespachoId == despachoId);
                var usuario = admin is not null && usuarios.TryGetValue(admin.UsuarioId, out var u)
                    ? u
                    : null;

                return new
                {
                    Despacho = despacho,
                    Envia = envia,
                    Recibe = recibe,
                    Correo = usuario?.CorreoElectronico,
                };
            })
            .Where(x => !string.IsNullOrWhiteSpace(x.Correo))
            .ToList();

        // Paso 5: enviar un correo por despacho, con los datos comunes de la medida y su propia participación.
        // Si un envío falla, la excepción se propaga y la medida no cambia de estado, así que puede reintentarse.
        var fechaEnvio = DateTime.UtcNow;
        foreach (var despachoInfo in despachosInvolucrados)
        {
            var datosDespacho = new DatoNotificacionMedida(
                ConsejoSeccional: consejoNombre,
                AcuerdoNumero: entidad.AcuerdoNumero,
                AcuerdoAnio: entidad.AcuerdoAnio,
                AcuerdoArchivo: entidad.AcuerdoArchivo,
                ResolucionNumero: entidad.ResolucionNumero,
                ResolucionAnio: entidad.ResolucionAnio,
                ResolucionArchivo: entidad.ResolucionArchivo,
                FechaInicio: entidad.FechaInicio,
                FechaFin: entidad.FechaFin,
                Descripcion: entidad.Descripcion,
                FechaEnvio: fechaEnvio,
                Reenvio: reenvio,
                ProcesosEnvía: despachoInfo.Envia,
                ProcesosRecibe: despachoInfo.Recibe);

            // Igual que la plantilla de referencia: es de descongestión si lo es el despacho o si solo recibe procesos.
            var esDespachoDescongestion = despachoInfo.Despacho.EsDescongestion
                || (despachoInfo.Recibe.Count > 0 && despachoInfo.Envia.Count == 0);

            await _servicioCorreo.EnviarNotificacionMedidaAsync(
                despachoInfo.Correo!,
                despachoInfo.Despacho.Nombre,
                despachoInfo.Despacho.Codigo,
                esDespachoDescongestion,
                datosDespacho,
                tokenCancelacion);
        }

        // Paso 6: marcar la medida como notificada y guardar.
        entidad.Notificar();
        await _contexto.SaveChangesAsync(tokenCancelacion);

        return new ResultadoMedida(EstadoOperacionMedida.Ok, entidad);
    }

    // Busca una medida rastreada del consejo del usuario. Devuelve el resultado de error si no puede continuar.
    private async Task<(MedidaDescongestion? Medida, ResultadoMedida? Estado)> BuscarMedidaDelConsejoAsync(
        Guid usuarioId,
        Guid id,
        CancellationToken tokenCancelacion)
    {
        if (await ObtenerConsejoUsuarioAsync(usuarioId, tokenCancelacion) is not Guid consejo)
        {
            return (null, new ResultadoMedida(EstadoOperacionMedida.UsuarioSinConsejo, null));
        }

        var medida = await _contexto.MedidasDescongestion
            .SingleOrDefaultAsync(
                medidaActual => medidaActual.Id == id && medidaActual.ConsejoSeccionalId == consejo,
                tokenCancelacion);

        if (medida is null)
        {
            return (null, new ResultadoMedida(EstadoOperacionMedida.NoEncontrada, null));
        }

        return (medida, null);
    }

    // Devuelve el consejo del usuario activo, o null si no existe, está inactivo o no tiene consejo.
    private async Task<Guid?> ObtenerConsejoUsuarioAsync(Guid usuarioId, CancellationToken tokenCancelacion)
    {
        return await _contexto.Usuarios
            .AsNoTracking()
            .Where(usuario => usuario.Id == usuarioId && usuario.Activo)
            .Select(usuario => usuario.ConsejoSeccionalId)
            .SingleOrDefaultAsync(tokenCancelacion);
    }

    /// <summary>
    /// Crea una medida de descongestión en estado "Creada", con sus distribuciones y administradores de despacho.
    /// El consejo seccional de la medida es el del usuario autenticado.
    /// </summary>
    /// <param name="usuarioId">Usuario autenticado que registra la medida.</param>
    /// <param name="solicitud">Datos de la medida, archivos, distribuciones y administradores.</param>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    /// <returns>El resultado con la medida creada o el motivo del rechazo.</returns>
    /// <exception cref="IOException">Si no se pueden guardar los archivos en la carpeta configurada.</exception>
    public async Task<ResultadoMedida> CrearAsync(
        Guid usuarioId,
        MedidaRequest solicitud,
        CancellationToken tokenCancelacion)
    {
        // Paso 1: obtener el consejo del usuario autenticado. La medida no acepta un consejo enviado por el cliente.
        var usuario = await _contexto.Usuarios
            .AsNoTracking()
            .SingleOrDefaultAsync(usuarioActual => usuarioActual.Id == usuarioId && usuarioActual.Activo, tokenCancelacion);

        if (usuario is null)
        {
            return new ResultadoMedida(EstadoOperacionMedida.UsuarioNoEncontrado, null);
        }

        if (usuario.ConsejoSeccionalId is not Guid consejoSeccionalId)
        {
            return new ResultadoMedida(EstadoOperacionMedida.UsuarioSinConsejo, null);
        }

        // Paso 2: validar las reglas de negocio antes de guardar archivos en disco.
        if (solicitud.FechaFin <= solicitud.FechaInicio)
        {
            return new ResultadoMedida(EstadoOperacionMedida.FechasInvalidas, null);
        }

        if (solicitud.Distribuciones.Any(distribucion => distribucion.DespachoOrigenId == distribucion.DespachoDestinoId))
        {
            return new ResultadoMedida(EstadoOperacionMedida.DistribucionInvalida, null);
        }

        if (!ArchivosValidos(solicitud))
        {
            return new ResultadoMedida(EstadoOperacionMedida.ArchivoInvalido, null);
        }

        if (!AdministradoresCorrespondenADistribucion(solicitud))
        {
            return new ResultadoMedida(EstadoOperacionMedida.AdministradoresInvalidos, null);
        }

        // Paso 3: guardar los archivos y persistir la medida. Si no queda guardada, se eliminan los archivos.
        var archivosGuardados = new List<string>();
        try
        {
            var nombreAcuerdo = await _almacenArchivos.GuardarAsync(solicitud.AcuerdoArchivo!, tokenCancelacion);
            archivosGuardados.Add(nombreAcuerdo);

            string? nombreResolucion = null;
            if (solicitud.ResolucionArchivo is not null)
            {
                nombreResolucion = await _almacenArchivos.GuardarAsync(solicitud.ResolucionArchivo, tokenCancelacion);
                archivosGuardados.Add(nombreResolucion);
            }

            var resultado = await PersistirAsync(
                consejoSeccionalId,
                usuarioId,
                solicitud,
                nombreAcuerdo,
                nombreResolucion,
                tokenCancelacion);

            if (resultado.Estado != EstadoOperacionMedida.Ok)
            {
                _almacenArchivos.Eliminar(archivosGuardados);
            }

            return resultado;
        }
        catch
        {
            _almacenArchivos.Eliminar(archivosGuardados);
            throw;
        }
    }

    // Cada despacho de la distribución (origen o destino) debe tener exactamente un administrador,
    // y los administradores solo pueden asignarse a despachos de la distribución.
    private static bool AdministradoresCorrespondenADistribucion(MedidaRequest solicitud)
    {
        var despachosDistribucion = solicitud.Distribuciones
            .SelectMany(distribucion => new[] { distribucion.DespachoOrigenId, distribucion.DespachoDestinoId })
            .ToHashSet();

        var despachosAdministrados = solicitud.Administradores
            .Select(administrador => administrador.DespachoId)
            .ToList();

        // Un despacho no puede tener dos administradores en la misma medida.
        if (despachosAdministrados.Count != despachosAdministrados.ToHashSet().Count)
        {
            return false;
        }

        return despachosDistribucion.SetEquals(despachosAdministrados);
    }

    // Verifica que el acuerdo esté presente y que los archivos opcionales, si llegan, sean válidos.
    private static bool ArchivosValidos(MedidaRequest solicitud)
    {
        if (solicitud.AcuerdoArchivo is null || !AlmacenArchivosMedida.EsArchivoValido(solicitud.AcuerdoArchivo))
        {
            return false;
        }

        return solicitud.ResolucionArchivo is null
            || AlmacenArchivosMedida.EsArchivoValido(solicitud.ResolucionArchivo);
    }

    // Agrega la medida y sus hijos, y los guarda con un único SaveChanges para que sea atómico.
    private async Task<ResultadoMedida> PersistirAsync(
        Guid consejoSeccionalId,
        Guid usuarioId,
        MedidaRequest solicitud,
        string nombreAcuerdo,
        string? nombreResolucion,
        CancellationToken tokenCancelacion)
    {
        var medida = new MedidaDescongestion(
            consejoSeccionalId,
            solicitud.AcuerdoNumero.Trim(),
            solicitud.AcuerdoAnio,
            nombreAcuerdo,
            solicitud.FechaInicio,
            solicitud.FechaFin,
            usuarioId,
            NormalizarTextoOpcional(solicitud.Descripcion),
            NormalizarTextoOpcional(solicitud.ResolucionNumero),
            solicitud.ResolucionAnio,
            nombreResolucion);

        _contexto.MedidasDescongestion.Add(medida);

        _contexto.MedidasDistribuciones.AddRange(solicitud.Distribuciones.Select(distribucion =>
            new MedidaDistribucion(
                medida.Id,
                distribucion.DespachoOrigenId,
                distribucion.DespachoDestinoId,
                distribucion.ProcesosAutorizados)));

        _contexto.MedidasAdministradores.AddRange(solicitud.Administradores.Select(administrador =>
            new MedidaAdministrador(medida.Id, administrador.DespachoId, administrador.UsuarioId)));

        try
        {
            await _contexto.SaveChangesAsync(tokenCancelacion);
            return new ResultadoMedida(EstadoOperacionMedida.Ok, medida);
        }
        catch (DbUpdateException excepcion) when (EsViolacionDeIndiceUnico(excepcion))
        {
            var estado = EsViolacionDeIndice(excepcion, IndiceAcuerdo)
                ? EstadoOperacionMedida.AcuerdoDuplicado
                : EstadoOperacionMedida.RegistroDuplicado;

            return new ResultadoMedida(estado, null);
        }
        catch (DbUpdateException excepcion) when (EsViolacionDeClaveForanea(excepcion))
        {
            // Un despacho o usuario referenciado no existe en la base de datos.
            return new ResultadoMedida(EstadoOperacionMedida.RelacionInvalida, null);
        }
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

    // El mensaje de SQL Server incluye el nombre del índice que se violó.
    private static bool EsViolacionDeIndice(DbUpdateException excepcion, string nombreIndice)
    {
        return excepcion.InnerException is SqlException sqlException
            && sqlException.Message.Contains(nombreIndice, StringComparison.Ordinal);
    }
}
