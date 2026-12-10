namespace Runpd.Api.Features.Procesos.Contracts;

/// <summary>
/// Resumen de una medida para el despacho origen autenticado.
/// </summary>
/// <param name="MedidaId">Identificador de la medida.</param>
/// <param name="DespachoOrigenId">Identificador del despacho origen.</param>
/// <param name="ConsejoSeccionalId">Identificador del consejo seccional.</param>
/// <param name="ConsejoSeccionalNombre">Nombre del consejo seccional.</param>
/// <param name="AcuerdoNumero">Número del acuerdo.</param>
/// <param name="AcuerdoAnio">Año del acuerdo.</param>
/// <param name="ResolucionNumero">Número de la resolución, si existe.</param>
/// <param name="ResolucionAnio">Año de la resolución, si existe.</param>
/// <param name="FechaInicio">Inicio de la vigencia.</param>
/// <param name="FechaFin">Fin de la vigencia.</param>
/// <param name="Descripcion">Descripción de la medida, si existe.</param>
/// <param name="Estado">Estado de la medida.</param>
/// <param name="Activo">Indica si la medida está activa.</param>
/// <param name="FechaRegistroUtc">Fecha de registro de la medida en UTC.</param>
/// <param name="DespachoOrigen">Datos del despacho origen.</param>
/// <param name="Destinos">Distribuciones del despacho origen hacia sus destinos.</param>
/// <param name="ProcesosAutorizados">Total de procesos autorizados para el despacho origen.</param>
/// <param name="ProcesosRegistrados">Total de procesos registrados y activos.</param>
/// <param name="ProcesosPendientes">Total de procesos pendientes de envío.</param>
/// <param name="ProcesosEnviados">Total de procesos enviados.</param>
/// <param name="CupoDisponible">Procesos que aún se pueden registrar.</param>
public sealed record MedidaOrigenResponse(
    Guid MedidaId,
    Guid DespachoOrigenId,
    Guid ConsejoSeccionalId,
    string ConsejoSeccionalNombre,
    string AcuerdoNumero,
    int AcuerdoAnio,
    string? ResolucionNumero,
    int? ResolucionAnio,
    DateOnly FechaInicio,
    DateOnly FechaFin,
    string? Descripcion,
    string Estado,
    bool Activo,
    DateTime FechaRegistroUtc,
    DespachoProcesoResponse DespachoOrigen,
    IReadOnlyList<DestinoDistribucionResponse> Destinos,
    int ProcesosAutorizados,
    int ProcesosRegistrados,
    int ProcesosPendientes,
    int ProcesosEnviados,
    int CupoDisponible);
