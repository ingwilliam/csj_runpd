namespace Runpd.Api.Features.Medidas.Contracts;

/// <summary>
/// Asigna un usuario como administrador de un despacho dentro de la medida.
/// </summary>
public sealed class MedidaAdministradorRequest
{
    /// <summary>
    /// Obtiene o establece el identificador del despacho que administra el usuario.
    /// </summary>
    public Guid DespachoId { get; init; }

    /// <summary>
    /// Obtiene o establece el identificador del usuario administrador del despacho.
    /// </summary>
    public Guid UsuarioId { get; init; }
}
