using System.ComponentModel.DataAnnotations;

namespace Runpd.Api.Features.Procesos.Contracts;

/// <summary>
/// Representa la solicitud de envío de un lote de procesos a un despacho destino.
/// </summary>
public sealed class EnvioProcesosRequest
{
    /// <summary>
    /// Obtiene o establece la distribución origen-destino del envío.
    /// </summary>
    [Required(ErrorMessage = "La distribución de destino es obligatoria.")]
    public Guid DistribucionId { get; init; }

    /// <summary>
    /// Obtiene o establece los procesos seleccionados para enviar.
    /// </summary>
    [MinLength(1, ErrorMessage = "Debe seleccionar al menos un proceso para enviar.")]
    public List<Guid> ProcesoIds { get; init; } = [];

    /// <summary>
    /// Obtiene o establece una nota opcional para el despacho destino.
    /// </summary>
    [StringLength(500, ErrorMessage = "La nota de envío no puede superar los 500 caracteres.")]
    public string? Nota { get; init; }
}
