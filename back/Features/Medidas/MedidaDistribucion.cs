namespace Runpd.Api.Features.Medidas;

/// <summary>
/// Representa la autorización de trasladar procesos desde un despacho origen hacia un despacho destino dentro de una medida.
/// </summary>
public sealed class MedidaDistribucion
{
    private MedidaDistribucion()
    {
    }

    /// <summary>
    /// Crea una distribución de procesos entre dos despachos de una medida.
    /// </summary>
    /// <param name="medidaId">Medida a la que pertenece la distribución.</param>
    /// <param name="despachoOrigenId">Despacho desde el que se trasladan los procesos.</param>
    /// <param name="despachoDestinoId">Despacho que recibe los procesos. Debe ser distinto del origen.</param>
    /// <param name="procesosAutorizados">Cantidad de procesos autorizados a trasladar.</param>
    public MedidaDistribucion(
        Guid medidaId,
        Guid despachoOrigenId,
        Guid despachoDestinoId,
        int procesosAutorizados)
    {
        Id = Guid.NewGuid();
        MedidaId = medidaId;
        DespachoOrigenId = despachoOrigenId;
        DespachoDestinoId = despachoDestinoId;
        ProcesosAutorizados = procesosAutorizados;
    }

    /// <summary>
    /// Obtiene el identificador de la distribución.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Obtiene el identificador de la medida a la que pertenece.
    /// </summary>
    public Guid MedidaId { get; private set; }

    /// <summary>
    /// Obtiene el identificador del despacho origen.
    /// </summary>
    public Guid DespachoOrigenId { get; private set; }

    /// <summary>
    /// Obtiene el identificador del despacho destino.
    /// </summary>
    public Guid DespachoDestinoId { get; private set; }

    /// <summary>
    /// Obtiene la cantidad de procesos autorizados. Siempre mayor que cero.
    /// </summary>
    public int ProcesosAutorizados { get; private set; }
}
