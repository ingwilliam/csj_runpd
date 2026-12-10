namespace Runpd.Api.Features.Procesos.Contracts;

/// <summary>
/// Parte (demandante o demandado) de un proceso.
/// </summary>
/// <param name="Id">Identificador de la parte.</param>
/// <param name="Rol">Demandante o Demandado.</param>
/// <param name="TipoPersona">Natural o Juridica.</param>
/// <param name="PrimerNombre">Primer nombre, si es persona natural.</param>
/// <param name="SegundoNombre">Segundo nombre, si es persona natural.</param>
/// <param name="PrimerApellido">Primer apellido, si es persona natural.</param>
/// <param name="SegundoApellido">Segundo apellido, si es persona natural.</param>
/// <param name="RazonSocial">Razón social, si es persona jurídica.</param>
/// <param name="NombreCompleto">Nombre listo para mostrar.</param>
/// <param name="CorreoElectronico">Correo electrónico de la parte.</param>
public sealed record ParteProcesoResponse(
    Guid Id,
    string Rol,
    string TipoPersona,
    string? PrimerNombre,
    string? SegundoNombre,
    string? PrimerApellido,
    string? SegundoApellido,
    string? RazonSocial,
    string NombreCompleto,
    string CorreoElectronico);

/// <summary>
/// Proceso registrado dentro de una medida de descongestión.
/// </summary>
/// <param name="Id">Identificador del proceso.</param>
/// <param name="MedidaId">Identificador de la medida.</param>
/// <param name="DistribucionId">Identificador de la distribución origen-destino.</param>
/// <param name="DespachoDestinoId">Identificador del despacho destino.</param>
/// <param name="DespachoDestinoCodigo">Código del despacho destino.</param>
/// <param name="DespachoDestinoNombre">Nombre del despacho destino.</param>
/// <param name="Codigo">Número de radicación del proceso.</param>
/// <param name="EstadoProceso">Estado procesal actual.</param>
/// <param name="FechaUltimaActuacion">Fecha de la última actuación.</param>
/// <param name="LinkProceso">Enlace al expediente, si existe.</param>
/// <param name="Observaciones">Observaciones, si existen.</param>
/// <param name="EstadoEnvio">Pendiente o Enviado.</param>
/// <param name="FechaEnvioUtc">Fecha de envío en UTC, si ya se envió.</param>
/// <param name="NotaEnvio">Nota de envío, si existe.</param>
/// <param name="Demandantes">Demandantes del proceso.</param>
/// <param name="Demandados">Demandados del proceso.</param>
public sealed record ProcesoResponse(
    Guid Id,
    Guid MedidaId,
    Guid DistribucionId,
    Guid DespachoDestinoId,
    string DespachoDestinoCodigo,
    string DespachoDestinoNombre,
    string Codigo,
    string EstadoProceso,
    DateOnly FechaUltimaActuacion,
    string? LinkProceso,
    string? Observaciones,
    string EstadoEnvio,
    DateTime? FechaEnvioUtc,
    string? NotaEnvio,
    IReadOnlyList<ParteProcesoResponse> Demandantes,
    IReadOnlyList<ParteProcesoResponse> Demandados);

/// <summary>
/// Página de procesos de una medida con el resumen del cupo.
/// </summary>
/// <param name="Medida">Resumen de la medida y sus destinos.</param>
/// <param name="Items">Procesos de la página solicitada.</param>
/// <param name="Pagina">Página devuelta.</param>
/// <param name="Tamano">Tamaño de página.</param>
/// <param name="Total">Total de procesos que cumplen la búsqueda.</param>
/// <param name="TotalPaginas">Total de páginas.</param>
public sealed record ProcesosPaginadosResponse(
    MedidaOrigenResponse Medida,
    IReadOnlyList<ProcesoResponse> Items,
    int Pagina,
    int Tamano,
    int Total,
    int TotalPaginas);
