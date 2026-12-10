using Runpd.Api.Features.Procesos.Contracts;

namespace Runpd.Api.Features.Procesos;

/// <summary>
/// Indica el resultado de una operación sobre procesos de descongestión.
/// </summary>
public enum EstadoOperacionProceso
{
    /// <summary>La operación se completó correctamente.</summary>
    Ok,

    /// <summary>El usuario autenticado no existe o está inactivo.</summary>
    UsuarioNoEncontrado,

    /// <summary>El usuario no está asignado como administrador del despacho origen en la medida.</summary>
    UsuarioSinAsignacion,

    /// <summary>La medida no existe.</summary>
    MedidaNoEncontrada,

    /// <summary>La medida no está activa, no fue notificada o está vencida.</summary>
    MedidaNoDisponible,

    /// <summary>La distribución no pertenece a la medida o su origen no es el despacho indicado.</summary>
    DistribucionNoValida,

    /// <summary>La distribución ya alcanzó la cantidad de procesos autorizados.</summary>
    CupoCompleto,

    /// <summary>Ya existe un proceso activo con el mismo código.</summary>
    CodigoDuplicado,

    /// <summary>Los datos del proceso o de sus partes no son válidos.</summary>
    DatosInvalidos,

    /// <summary>El proceso no existe o está inactivo.</summary>
    ProcesoNoEncontrado,

    /// <summary>El proceso ya fue enviado y no admite cambios.</summary>
    ProcesoEnviado,

    /// <summary>No se seleccionaron procesos para enviar.</summary>
    SinProcesos,

    /// <summary>El despacho destino no tiene un administrador activo con correo.</summary>
    DestinoSinAdministrador
}

/// <summary>
/// Resultado de una operación sobre un proceso.
/// </summary>
/// <param name="Estado">Estado de la operación.</param>
/// <param name="Datos">Proceso resultante cuando la operación es exitosa.</param>
public sealed record ResultadoProceso(EstadoOperacionProceso Estado, ProcesoResponse? Datos);

/// <summary>
/// Resultado de una consulta paginada de procesos.
/// </summary>
/// <param name="Estado">Estado de la operación.</param>
/// <param name="Datos">Página de procesos cuando la operación es exitosa.</param>
public sealed record ResultadoListadoProcesos(
    EstadoOperacionProceso Estado,
    ProcesosPaginadosResponse? Datos);

/// <summary>
/// Resultado del envío de procesos al despacho destino.
/// </summary>
/// <param name="Estado">Estado de la operación.</param>
/// <param name="Datos">Datos del envío cuando la operación es exitosa.</param>
public sealed record ResultadoEnvioProcesos(
    EstadoOperacionProceso Estado,
    EnvioProcesosResponse? Datos);
