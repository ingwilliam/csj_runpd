using System.ComponentModel.DataAnnotations;

namespace Runpd.Api.Features.Medidas.Contracts;

/// <summary>
/// Parámetros de paginación y búsqueda del listado de medidas.
/// </summary>
public sealed class ListarMedidasQuery
{
    /// <summary>
    /// Obtiene o establece la página solicitada, desde 1.
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "La página debe ser mayor o igual a 1.")]
    public int Pagina { get; init; } = 1;

    /// <summary>
    /// Obtiene o establece el tamaño de página. Máximo 100.
    /// </summary>
    [Range(1, 100, ErrorMessage = "El tamaño de página debe estar entre 1 y 100.")]
    public int Tamano { get; init; } = 20;

    /// <summary>
    /// Obtiene o establece el texto a buscar en el número del acuerdo.
    /// </summary>
    [StringLength(100, ErrorMessage = "La búsqueda no puede superar los 100 caracteres.")]
    public string? Busqueda { get; init; }

    /// <summary>
    /// Obtiene o establece el filtro por estado de la medida.
    /// </summary>
    public EstadoMedidaFiltro Estado { get; init; } = EstadoMedidaFiltro.Todos;
}
