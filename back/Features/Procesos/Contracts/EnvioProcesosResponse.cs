namespace Runpd.Api.Features.Procesos.Contracts;

/// <summary>
/// Resultado del envío de procesos al despacho destino.
/// </summary>
/// <param name="Enviados">Cantidad de procesos enviados.</param>
/// <param name="DestinatarioNombre">Nombre del administrador del despacho destino.</param>
/// <param name="DestinatarioCorreo">Correo del administrador del despacho destino.</param>
/// <param name="Copias">Correos del consejo seccional que recibieron copia.</param>
/// <param name="FechaEnvioUtc">Fecha y hora UTC del envío.</param>
public sealed record EnvioProcesosResponse(
    int Enviados,
    string DestinatarioNombre,
    string DestinatarioCorreo,
    IReadOnlyList<string> Copias,
    DateTime FechaEnvioUtc);

/// <summary>
/// Catálogos que alimentan el formulario de registro de procesos.
/// </summary>
/// <param name="EstadosProceso">Estados procesales disponibles.</param>
/// <param name="TiposPersona">Tipos de persona disponibles.</param>
/// <param name="RolesParte">Roles de parte disponibles.</param>
public sealed record CatalogosProcesosResponse(
    IReadOnlyList<string> EstadosProceso,
    IReadOnlyList<string> TiposPersona,
    IReadOnlyList<string> RolesParte);
