using Runpd.Api.Features.Despachos;

namespace Runpd.Api.Features.Usuarios;

/// <summary>
/// Indica si el despacho de un usuario es válido para sus roles.
/// </summary>
public enum EstadoDespachoUsuario
{
    /// <summary>
    /// El despacho es válido para los roles del usuario (o no aplica).
    /// </summary>
    Ok,

    /// <summary>
    /// El usuario tiene el rol de Administrador del Despacho pero no se indicó despacho.
    /// </summary>
    DespachoRequerido,

    /// <summary>
    /// El despacho indicado no existe, está inactivo o no pertenece al consejo seccional.
    /// </summary>
    DespachoInvalido,

    /// <summary>
    /// El despacho ya está asignado a otro administrador.
    /// </summary>
    DespachoOcupado
}

/// <summary>
/// Resultado de validar el despacho de un usuario.
/// </summary>
/// <param name="Estado">Estado de la validación.</param>
/// <param name="Despacho">Despacho a asignar cuando el estado es <see cref="EstadoDespachoUsuario.Ok"/>; <see langword="null"/> si el usuario no lo necesita.</param>
public sealed record ResolucionDespachoUsuario(EstadoDespachoUsuario Estado, Despacho? Despacho);
