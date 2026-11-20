namespace Runpd.Api.Features.Medidas.Contracts;

/// <summary>
/// Representa una medida de descongestión creada.
/// </summary>
/// <param name="Id">Identificador de la medida.</param>
/// <param name="ConsejoSeccionalId">Consejo seccional que materializa la medida.</param>
/// <param name="AcuerdoNumero">Número del acuerdo.</param>
/// <param name="AcuerdoAnio">Año del acuerdo.</param>
/// <param name="AcuerdoArchivo">Nombre del archivo del acuerdo.</param>
/// <param name="FechaInicio">Inicio de la vigencia.</param>
/// <param name="FechaFin">Fin de la vigencia.</param>
/// <param name="Descripcion">Descripción u objeto de la medida.</param>
/// <param name="ResolucionNumero">Número de la resolución, si se registró.</param>
/// <param name="ResolucionAnio">Año de la resolución, si se registró.</param>
/// <param name="ResolucionArchivo">Nombre del archivo de la resolución, si se registró.</param>
/// <param name="FechaRegistroUtc">Fecha de registro en UTC.</param>
    /// <param name="CreadoPorUsuarioId">Usuario que registró la medida.</param>
    /// <param name="Estado">Estado de la medida.</param>
    /// <param name="Activo">Indica si la medida está activa.</param>
public sealed record MedidaResponse(
    Guid Id,
    Guid ConsejoSeccionalId,
    string AcuerdoNumero,
    int AcuerdoAnio,
    string AcuerdoArchivo,
    DateOnly FechaInicio,
    DateOnly FechaFin,
    string? Descripcion,
    string? ResolucionNumero,
    int? ResolucionAnio,
    string? ResolucionArchivo,
    DateTime FechaRegistroUtc,
    Guid CreadoPorUsuarioId,
    string Estado,
    bool Activo);
