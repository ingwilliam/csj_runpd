using System.ComponentModel.DataAnnotations;

namespace Runpd.Api.Features.Usuarios.Contracts;

/// <summary>
/// Representa el conjunto de roles que debe tener un usuario.
/// </summary>
public sealed class UpdateRolesRequest
{
    /// <summary>
    /// Obtiene o establece los identificadores de los roles activos que se asignarán.
    /// </summary>
    [Required(ErrorMessage = "La lista de roles es obligatoria.")]
    public IReadOnlyCollection<Guid> Roles { get; init; } = Array.Empty<Guid>();

    /// <summary>
    /// Obtiene o establece el consejo seccional final del usuario.
    /// Si se omite, se conserva el consejo actual. Se limpia cuando ningún rol final lo exige.
    /// </summary>
    public Guid? ConsejoSeccionalId { get; init; }

    /// <summary>
    /// Obtiene o establece el despacho final del usuario.
    /// Si se omite, se conserva el actual. Es obligatorio si el rol de Administrador del Despacho
    /// queda asignado y se limpia cuando el rol no está presente.
    /// </summary>
    public Guid? DespachoId { get; init; }
}
