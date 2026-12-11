namespace Runpd.Api.Features.Medidas.Contracts;

/// <summary>
/// Opciones para registrar una medida: despachos activos del consejo del usuario.
/// </summary>
/// <param name="Despachos">Despachos activos del consejo seccional.</param>
public sealed record OpcionesMedidaResponse(
    IReadOnlyList<OpcionDespachoMedida> Despachos);

/// <summary>
/// Despacho que puede seleccionarse en una medida.
/// </summary>
/// <param name="Id">Identificador del despacho.</param>
/// <param name="Codigo">Código del despacho.</param>
/// <param name="Nombre">Nombre del despacho.</param>
/// <param name="TieneAdministrador">Indica si el despacho tiene un administrador activo asignado.</param>
/// <param name="Administrador">Usuario asignado al despacho, activo o inactivo.</param>
public sealed record OpcionDespachoMedida(
    Guid Id,
    string Codigo,
    string Nombre,
    bool TieneAdministrador,
    OpcionAdministradorDespacho? Administrador);

/// <summary>
/// Usuario asignado como administrador de un despacho.
/// </summary>
/// <param name="Id">Identificador del usuario.</param>
/// <param name="PrimerNombre">Primer nombre.</param>
/// <param name="SegundoNombre">Segundo nombre, si existe.</param>
/// <param name="PrimerApellido">Primer apellido.</param>
/// <param name="SegundoApellido">Segundo apellido, si existe.</param>
/// <param name="CorreoElectronico">Correo electrónico.</param>
/// <param name="Activo">Indica si el usuario está activo.</param>
public sealed record OpcionAdministradorDespacho(
    Guid Id,
    string PrimerNombre,
    string? SegundoNombre,
    string PrimerApellido,
    string? SegundoApellido,
    string CorreoElectronico,
    bool Activo);
