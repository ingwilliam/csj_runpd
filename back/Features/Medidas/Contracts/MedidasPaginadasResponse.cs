namespace Runpd.Api.Features.Medidas.Contracts;

/// <summary>
/// Página del listado de medidas con los totales de la búsqueda.
/// </summary>
/// <param name="Items">Medidas de la página.</param>
/// <param name="Pagina">Página devuelta.</param>
/// <param name="Tamano">Tamaño de página.</param>
/// <param name="Total">Total de medidas que cumplen la búsqueda y el estado.</param>
/// <param name="TotalPaginas">Cantidad de páginas.</param>
/// <param name="TotalMedidas">Total de medidas, sin búsqueda ni estado.</param>
/// <param name="TotalCreadas">Total de medidas creadas, sin búsqueda.</param>
    /// <param name="TotalNotificadas">Total de medidas notificadas, sin búsqueda.</param>
    /// <param name="TotalActivas">Total de medidas activas, sin búsqueda.</param>
    /// <param name="TotalInactivas">Total de medidas inactivas, sin búsqueda.</param>
public sealed record MedidasPaginadasResponse(
    IReadOnlyList<MedidaResumenResponse> Items,
    int Pagina,
    int Tamano,
    int Total,
    int TotalPaginas,
    int TotalMedidas,
    int TotalCreadas,
    int TotalNotificadas,
    int TotalActivas,
    int TotalInactivas);

/// <summary>
/// Resumen de una medida para el listado.
/// </summary>
/// <param name="Id">Identificador de la medida.</param>
/// <param name="ConsejoSeccionalNombre">Nombre del consejo seccional que materializa la medida.</param>
/// <param name="AcuerdoNumero">Número del acuerdo.</param>
/// <param name="AcuerdoAnio">Año del acuerdo.</param>
/// <param name="FechaInicio">Inicio de la vigencia.</param>
/// <param name="FechaFin">Fin de la vigencia.</param>
/// <param name="Descripcion">Descripción de la medida.</param>
/// <param name="ResolucionNumero">Número de la resolución, si existe.</param>
/// <param name="ResolucionAnio">Año de la resolución, si existe.</param>
/// <param name="TotalDistribuciones">Cantidad de traslados de procesos registrados.</param>
    /// <param name="FechaRegistroUtc">Fecha de registro en UTC.</param>
    /// <param name="Estado">Estado de la medida.</param>
    /// <param name="Activo">Indica si la medida está activa.</param>
public sealed record MedidaResumenResponse(
    Guid Id,
    string ConsejoSeccionalNombre,
    string AcuerdoNumero,
    int AcuerdoAnio,
    DateOnly FechaInicio,
    DateOnly FechaFin,
    string? Descripcion,
    string? ResolucionNumero,
    int? ResolucionAnio,
    int TotalDistribuciones,
    DateTime FechaRegistroUtc,
    string Estado,
    bool Activo);
