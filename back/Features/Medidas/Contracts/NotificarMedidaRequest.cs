namespace Runpd.Api.Features.Medidas.Contracts;

/// <summary>
/// Parámetros para notificar una medida de descongestión.
/// </summary>
/// <param name="Reenvio">Indica si es un reenvío de la notificación.</param>
public sealed record NotificarMedidaRequest(bool Reenvio = false);
