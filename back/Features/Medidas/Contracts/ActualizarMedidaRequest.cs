namespace Runpd.Api.Features.Medidas.Contracts;

/// <summary>
/// Datos para actualizar una medida, enviados como <c>multipart/form-data</c>.
/// Tiene los mismos campos que el registro; los archivos son opcionales y, si no se envían,
/// se conserva el archivo actual.
/// </summary>
public sealed class ActualizarMedidaRequest : MedidaRequest;
