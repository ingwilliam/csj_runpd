using System.ComponentModel.DataAnnotations;

namespace Runpd.Api.Features.Medidas.Contracts;

/// <summary>
/// Representa un traslado autorizado de procesos desde un despacho origen hacia un despacho destino.
/// </summary>
public sealed class MedidaDistribucionRequest
{
    /// <summary>
    /// Obtiene o establece el identificador del despacho que envía los procesos.
    /// </summary>
    public Guid DespachoOrigenId { get; init; }

    /// <summary>
    /// Obtiene o establece el identificador del despacho que recibe los procesos.
    /// </summary>
    public Guid DespachoDestinoId { get; init; }

    /// <summary>
    /// Obtiene o establece la cantidad de procesos autorizados a trasladar.
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Los procesos autorizados deben ser mayores que cero.")]
    public int ProcesosAutorizados { get; init; }
}
