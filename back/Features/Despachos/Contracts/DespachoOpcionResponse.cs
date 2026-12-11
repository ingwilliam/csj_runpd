namespace Runpd.Api.Features.Despachos.Contracts;

/// <summary>
/// Despacho que puede seleccionarse en un formulario.
/// </summary>
/// <param name="Id">Identificador del despacho.</param>
/// <param name="Codigo">Código del despacho.</param>
/// <param name="Nombre">Nombre del despacho.</param>
public sealed record DespachoOpcionResponse(Guid Id, string Codigo, string Nombre);
