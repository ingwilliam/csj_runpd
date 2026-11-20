namespace Runpd.Api.Features.Medidas.Contracts;

/// <summary>
/// Filtros disponibles para el listado de medidas según su estado.
/// </summary>
public enum EstadoMedidaFiltro
{
    /// <summary>Incluye las medidas de todos los estados.</summary>
    Todos,

    /// <summary>Incluye solo las medidas creadas.</summary>
    Creadas,

    /// <summary>Incluye solo las medidas notificadas.</summary>
    Notificadas,

    /// <summary>Incluye solo las medidas inactivas.</summary>
    Inactivas
}
