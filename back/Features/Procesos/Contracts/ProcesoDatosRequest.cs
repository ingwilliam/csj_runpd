using System.ComponentModel.DataAnnotations;

namespace Runpd.Api.Features.Procesos.Contracts;

/// <summary>
/// Representa los datos editables de un proceso de descongestión.
/// </summary>
public class ProcesoDatosRequest
{
    /// <summary>
    /// Obtiene o establece el número de radicación del proceso.
    /// </summary>
    [Required(ErrorMessage = "El código del proceso es obligatorio.")]
    [RegularExpression(@"^\d{23}$", ErrorMessage = "El código del proceso debe tener exactamente 23 dígitos.")]
    public string Codigo { get; init; } = string.Empty;

    /// <summary>
    /// Obtiene o establece el estado procesal actual.
    /// </summary>
    [Required(ErrorMessage = "El estado del proceso es obligatorio.")]
    [StringLength(100, ErrorMessage = "El estado del proceso no puede superar los 100 caracteres.")]
    public string EstadoProceso { get; init; } = string.Empty;

    /// <summary>
    /// Obtiene o establece la fecha de la última actuación.
    /// </summary>
    [Required(ErrorMessage = "La fecha de última actuación es obligatoria.")]
    public DateOnly FechaUltimaActuacion { get; init; }

    /// <summary>
    /// Obtiene o establece el enlace al expediente en línea.
    /// </summary>
    [StringLength(500, ErrorMessage = "El enlace no puede superar los 500 caracteres.")]
    public string? LinkProceso { get; init; }

    /// <summary>
    /// Obtiene o establece las observaciones del proceso.
    /// </summary>
    [StringLength(1000, ErrorMessage = "Las observaciones no pueden superar los 1000 caracteres.")]
    public string? Observaciones { get; init; }

    /// <summary>
    /// Obtiene o establece los demandantes del proceso.
    /// </summary>
    [MinLength(1, ErrorMessage = "Debe registrar al menos un demandante.")]
    public List<ParteProcesoRequest> Demandantes { get; init; } = [];

    /// <summary>
    /// Obtiene o establece los demandados del proceso.
    /// </summary>
    [MinLength(1, ErrorMessage = "Debe registrar al menos un demandado.")]
    public List<ParteProcesoRequest> Demandados { get; init; } = [];
}

/// <summary>
/// Representa los datos de un proceso nuevo, incluida la distribución destino.
/// </summary>
public sealed class CrearProcesoRequest : ProcesoDatosRequest
{
    /// <summary>
    /// Obtiene o establece la distribución origen-destino a la que se asocia el proceso.
    /// </summary>
    [Required(ErrorMessage = "La distribución de destino es obligatoria.")]
    public Guid DistribucionId { get; init; }
}
