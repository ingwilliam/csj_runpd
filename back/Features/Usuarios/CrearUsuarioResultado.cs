namespace Runpd.Api.Features.Usuarios;

/// <summary>
/// Indica el resultado de intentar crear un usuario.
/// </summary>
public enum EstadoCrearUsuario
{
    /// <summary>
    /// El usuario se creó correctamente.
    /// </summary>
    Ok,

    /// <summary>
    /// El correo electrónico ya está registrado.
    /// </summary>
    CorreoDuplicado,

    /// <summary>
    /// Uno o más roles solicitados no existen o están inactivos.
    /// </summary>
    RolInvalido,

    /// <summary>
    /// El usuario tiene el rol de Administrador del Consejo Seccional y no se indicó consejo.
    /// </summary>
    ConsejoRequerido,

    /// <summary>
    /// El consejo seccional indicado no existe o está inactivo.
    /// </summary>
    ConsejoInvalido,

    /// <summary>
    /// El usuario tiene el rol de Administrador del Despacho y no se indicó despacho.
    /// </summary>
    DespachoRequerido,

    /// <summary>
    /// El despacho indicado no existe, está inactivo o no pertenece al consejo seccional.
    /// </summary>
    DespachoInvalido,

    /// <summary>
    /// El despacho ya está asignado a otro administrador.
    /// </summary>
    DespachoOcupado,

    /// <summary>
    /// Otra restricción de unicidad impidió guardar el usuario.
    /// </summary>
    ConflictoDatos
}

/// <summary>
/// Resultado de crear un usuario.
/// </summary>
/// <param name="Estado">Estado de la operación.</param>
/// <param name="Usuario">Usuario creado cuando el estado es <see cref="EstadoCrearUsuario.Ok"/>.</param>
public sealed record CrearUsuarioResultado(EstadoCrearUsuario Estado, Usuario? Usuario);
