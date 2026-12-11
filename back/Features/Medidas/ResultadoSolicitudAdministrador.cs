namespace Runpd.Api.Features.Medidas;

/// <summary>
/// Indica el resultado de solicitar la creación de un administrador de despacho.
/// </summary>
public enum EstadoSolicitudAdministrador
{
    /// <summary>La solicitud se envió correctamente.</summary>
    Ok,

    /// <summary>El usuario autenticado no existe, está inactivo o no tiene consejo.</summary>
    UsuarioSinConsejo,

    /// <summary>El despacho no existe o está inactivo.</summary>
    DespachoNoEncontrado,

    /// <summary>Los datos del nuevo administrador no son válidos.</summary>
    DatosInvalidos,

    /// <summary>El despacho no pertenece al consejo seccional del usuario.</summary>
    DespachoFueraDelConsejo,

    /// <summary>El despacho ya tiene un administrador activo.</summary>
    DespachoConAdministrador,

    /// <summary>El cambio se solicitó para un despacho sin administrador asignado.</summary>
    SinAdministradorActual,

    /// <summary>Los datos propuestos son iguales al administrador actual.</summary>
    SinCambios,

    /// <summary>No hay Administradores del sistema activos con correo.</summary>
    SinAdministradoresDelSistema,

    /// <summary>No se pudo enviar el correo de solicitud.</summary>
    ErrorEnvioCorreo
}

/// <summary>
/// Resultado de solicitar la creación de un administrador de despacho.
/// </summary>
/// <param name="Estado">Estado de la solicitud.</param>
public sealed record ResultadoSolicitudAdministrador(EstadoSolicitudAdministrador Estado);
