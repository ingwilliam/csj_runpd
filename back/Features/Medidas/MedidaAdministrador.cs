namespace Runpd.Api.Features.Medidas;

/// <summary>
/// Representa el administrador de un despacho dentro de una medida, único autorizado para registrar
/// (origen) o gestionar (destino) los procesos de esa medida.
/// </summary>
public sealed class MedidaAdministrador
{
    private MedidaAdministrador()
    {
    }

    /// <summary>
    /// Asigna un administrador a un despacho de una medida.
    /// </summary>
    /// <param name="medidaId">Medida en la que actúa el administrador.</param>
    /// <param name="despachoId">Despacho que administra en la medida.</param>
    /// <param name="usuarioId">Usuario con rol de Administrador del Despacho.</param>
    public MedidaAdministrador(Guid medidaId, Guid despachoId, Guid usuarioId)
    {
        Id = Guid.NewGuid();
        MedidaId = medidaId;
        DespachoId = despachoId;
        UsuarioId = usuarioId;
    }

    /// <summary>
    /// Obtiene el identificador de la asignación.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Obtiene el identificador de la medida.
    /// </summary>
    public Guid MedidaId { get; private set; }

    /// <summary>
    /// Obtiene el identificador del despacho administrado.
    /// </summary>
    public Guid DespachoId { get; private set; }

    /// <summary>
    /// Obtiene el identificador del usuario administrador. Un mismo usuario puede administrar varios despachos de la medida.
    /// </summary>
    public Guid UsuarioId { get; private set; }
}
