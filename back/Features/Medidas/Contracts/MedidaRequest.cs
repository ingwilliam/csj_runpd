using System.ComponentModel.DataAnnotations;

namespace Runpd.Api.Features.Medidas.Contracts;

/// <summary>
/// Representa los datos de una medida de descongestión enviados como <c>multipart/form-data</c>,
/// junto con sus archivos, distribuciones de procesos y administradores por despacho.
/// </summary>
public class MedidaRequest
{
    /// <summary>
    /// Obtiene o establece el número del acuerdo del Consejo Superior de la Judicatura.
    /// </summary>
    [Required(ErrorMessage = "El número del acuerdo es obligatorio.")]
    [StringLength(50, ErrorMessage = "El número del acuerdo no puede superar los 50 caracteres.")]
    public string AcuerdoNumero { get; init; } = string.Empty;

    /// <summary>
    /// Obtiene o establece el año de expedición del acuerdo.
    /// </summary>
    [Range(1900, 2100, ErrorMessage = "El año del acuerdo debe estar entre 1900 y 2100.")]
    public int AcuerdoAnio { get; init; }

    /// <summary>
    /// Obtiene o establece la fecha de inicio de la vigencia de la medida.
    /// </summary>
    [Required(ErrorMessage = "La fecha de inicio es obligatoria.")]
    public DateOnly FechaInicio { get; init; }

    /// <summary>
    /// Obtiene o establece la fecha de fin de la vigencia de la medida.
    /// </summary>
    [Required(ErrorMessage = "La fecha de fin es obligatoria.")]
    public DateOnly FechaFin { get; init; }

    /// <summary>
    /// Obtiene o establece la descripción u objeto de la medida.
    /// </summary>
    [StringLength(300, ErrorMessage = "La descripción no puede superar los 300 caracteres.")]
    public string? Descripcion { get; init; }

    /// <summary>
    /// Obtiene o establece el número de la resolución de creación de despachos.
    /// </summary>
    [StringLength(50, ErrorMessage = "El número de la resolución no puede superar los 50 caracteres.")]
    public string? ResolucionNumero { get; init; }

    /// <summary>
    /// Obtiene o establece el año de la resolución de creación de despachos.
    /// </summary>
    [Range(1900, 2100, ErrorMessage = "El año de la resolución debe estar entre 1900 y 2100.")]
    public int? ResolucionAnio { get; init; }

    /// <summary>
    /// Obtiene o establece el archivo del acuerdo. Es obligatorio y debe ser PDF, Word o Excel.
    /// </summary>
    public IFormFile? AcuerdoArchivo { get; init; }

    /// <summary>
    /// Obtiene o establece el archivo de la resolución. Es opcional y debe ser PDF, Word o Excel.
    /// </summary>
    public IFormFile? ResolucionArchivo { get; init; }

    /// <summary>
    /// Obtiene o establece los traslados de procesos autorizados entre despachos.
    /// </summary>
    [MinLength(1, ErrorMessage = "Debes registrar al menos una distribución de procesos.")]
    public List<MedidaDistribucionRequest> Distribuciones { get; init; } = [];

    /// <summary>
    /// Obtiene o establece los administradores asignados a cada despacho de la medida.
    /// </summary>
    [MinLength(1, ErrorMessage = "Debes registrar al menos un administrador de despacho.")]
    public List<MedidaAdministradorRequest> Administradores { get; init; } = [];
}
