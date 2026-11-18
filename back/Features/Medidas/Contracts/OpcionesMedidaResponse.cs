namespace Runpd.Api.Features.Medidas.Contracts;

/// <summary>
/// Opciones para registrar una medida: despachos activos y administradores de despacho del consejo del usuario.
/// </summary>
/// <param name="Despachos">Despachos activos del consejo seccional.</param>
/// <param name="Usuarios">Usuarios activos con rol de Administrador del Despacho del consejo seccional.</param>
public sealed record OpcionesMedidaResponse(
    IReadOnlyList<OpcionDespachoMedida> Despachos,
    IReadOnlyList<OpcionUsuarioMedida> Usuarios);

/// <summary>
/// Despacho que puede seleccionarse en una medida.
/// </summary>
/// <param name="Id">Identificador del despacho.</param>
/// <param name="Codigo">Código del despacho.</param>
/// <param name="Nombre">Nombre del despacho.</param>
public sealed record OpcionDespachoMedida(Guid Id, string Codigo, string Nombre);

/// <summary>
/// Usuario que puede asignarse como administrador de un despacho en una medida.
/// </summary>
/// <param name="Id">Identificador del usuario.</param>
/// <param name="PrimerNombre">Primer nombre.</param>
/// <param name="SegundoNombre">Segundo nombre, si existe.</param>
/// <param name="PrimerApellido">Primer apellido.</param>
/// <param name="SegundoApellido">Segundo apellido, si existe.</param>
/// <param name="CorreoElectronico">Correo electrónico del usuario.</param>
public sealed record OpcionUsuarioMedida(
    Guid Id,
    string PrimerNombre,
    string? SegundoNombre,
    string PrimerApellido,
    string? SegundoApellido,
    string CorreoElectronico);
