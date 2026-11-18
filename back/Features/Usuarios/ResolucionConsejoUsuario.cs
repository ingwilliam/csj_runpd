using Runpd.Api.Features.TablasMaestras.ConsejosSeccionales;

namespace Runpd.Api.Features.Usuarios;

/// <summary>
/// Indica si el consejo seccional de un usuario es válido para sus roles.
/// </summary>
public enum EstadoConsejoUsuario
{
    /// <summary>
    /// El consejo es válido para los roles del usuario (o no aplica).
    /// </summary>
    Ok,

    /// <summary>
    /// El usuario tiene el rol de Administrador del Consejo Seccional pero no se indicó consejo.
    /// </summary>
    ConsejoRequerido,

    /// <summary>
    /// El consejo indicado no existe o está inactivo.
    /// </summary>
    ConsejoInvalido
}

/// <summary>
/// Resultado de validar el consejo seccional de un usuario.
/// </summary>
/// <param name="Estado">Estado de la validación.</param>
/// <param name="Consejo">Consejo a asignar cuando el estado es <see cref="EstadoConsejoUsuario.Ok"/>; <see langword="null"/> si el usuario no lo necesita.</param>
public sealed record ResolucionConsejoUsuario(EstadoConsejoUsuario Estado, MaestraConsejoSeccional? Consejo);
