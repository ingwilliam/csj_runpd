namespace Runpd.Api.Features.Medidas.Contracts;

/// <summary>
/// Detalle completo de una medida, con sus traslados de procesos y administradores.
/// </summary>
/// <param name="Id">Identificador de la medida.</param>
/// <param name="ConsejoSeccionalId">Consejo seccional que materializa la medida.</param>
/// <param name="ConsejoSeccionalNombre">Nombre del consejo seccional.</param>
/// <param name="AcuerdoNumero">Número del acuerdo.</param>
/// <param name="AcuerdoAnio">Año del acuerdo.</param>
/// <param name="AcuerdoArchivo">Nombre del archivo del acuerdo.</param>
/// <param name="FechaInicio">Inicio de la vigencia.</param>
/// <param name="FechaFin">Fin de la vigencia.</param>
/// <param name="Descripcion">Descripción de la medida.</param>
/// <param name="ResolucionNumero">Número de la resolución de creación de despachos, si existe.</param>
/// <param name="ResolucionAnio">Año de la resolución, si existe.</param>
/// <param name="ResolucionArchivo">Nombre del archivo de la resolución, si existe.</param>
    /// <param name="FechaRegistroUtc">Fecha de registro en UTC.</param>
    /// <param name="Estado">Estado de la medida.</param>
    /// <param name="Activo">Indica si la medida está activa.</param>
    /// <param name="Distribuciones">Traslados de procesos autorizados.</param>
    /// <param name="Administradores">Administradores asignados a cada despacho.</param>
public sealed record MedidaDetalleResponse(
    Guid Id,
    Guid ConsejoSeccionalId,
    string ConsejoSeccionalNombre,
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
    string Estado,
    bool Activo,
    IReadOnlyList<DistribucionMedidaResponse> Distribuciones,
    IReadOnlyList<AdministradorMedidaResponse> Administradores);

/// <summary>
/// Traslado de procesos entre dos despachos dentro de una medida.
/// </summary>
/// <param name="DespachoOrigenId">Identificador del despacho origen.</param>
/// <param name="DespachoOrigenCodigo">Código del despacho origen.</param>
/// <param name="DespachoOrigenNombre">Nombre del despacho origen.</param>
/// <param name="DespachoDestinoId">Identificador del despacho destino.</param>
/// <param name="DespachoDestinoCodigo">Código del despacho destino.</param>
/// <param name="DespachoDestinoNombre">Nombre del despacho destino.</param>
/// <param name="ProcesosAutorizados">Cantidad de procesos autorizados.</param>
public sealed record DistribucionMedidaResponse(
    Guid DespachoOrigenId,
    string DespachoOrigenCodigo,
    string DespachoOrigenNombre,
    Guid DespachoDestinoId,
    string DespachoDestinoCodigo,
    string DespachoDestinoNombre,
    int ProcesosAutorizados);

/// <summary>
/// Administrador asignado a un despacho dentro de una medida.
/// </summary>
/// <param name="DespachoId">Identificador del despacho.</param>
/// <param name="UsuarioId">Identificador del usuario administrador.</param>
/// <param name="DespachoCodigo">Código del despacho.</param>
/// <param name="DespachoNombre">Nombre del despacho.</param>
/// <param name="PrimerNombre">Primer nombre del administrador.</param>
/// <param name="SegundoNombre">Segundo nombre, si existe.</param>
/// <param name="PrimerApellido">Primer apellido del administrador.</param>
/// <param name="SegundoApellido">Segundo apellido, si existe.</param>
/// <param name="CorreoElectronico">Correo del administrador.</param>
public sealed record AdministradorMedidaResponse(
    Guid DespachoId,
    string DespachoCodigo,
    string DespachoNombre,
    string PrimerNombre,
    string? SegundoNombre,
    string PrimerApellido,
    string? SegundoApellido,
    string CorreoElectronico,
    Guid UsuarioId,
    bool Activo);
