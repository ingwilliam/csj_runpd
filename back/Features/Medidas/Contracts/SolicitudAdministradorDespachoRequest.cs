using System.ComponentModel.DataAnnotations;

namespace Runpd.Api.Features.Medidas.Contracts;

/// <summary>
/// Solicitud para crear o cambiar el Administrador del Despacho de un despacho del consejo seccional.
/// </summary>
public sealed class SolicitudAdministradorDespachoRequest
{
    /// <summary>
    /// Obtiene o establece el identificador del despacho.
    /// </summary>
    [Required(ErrorMessage = "El despacho es obligatorio.")]
    public Guid DespachoId { get; init; }

    /// <summary>
    /// Obtiene o establece el tipo de solicitud: creación o cambio.
    /// </summary>
    [Required(ErrorMessage = "El tipo de solicitud es obligatorio.")]
    public TipoSolicitudAdministrador Tipo { get; init; }

    /// <summary>
    /// Obtiene o establece los datos propuestos para el nuevo administrador.
    /// </summary>
    [Required(ErrorMessage = "Los datos del nuevo administrador son obligatorios.")]
    public NuevoAdministradorSolicitudRequest NuevoAdministrador { get; init; } = new();
}

/// <summary>
/// Datos personales propuestos para el nuevo administrador del despacho.
/// </summary>
public sealed class NuevoAdministradorSolicitudRequest
{
    /// <summary>
    /// Obtiene o establece el primer nombre.
    /// </summary>
    [Required(ErrorMessage = "El primer nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El primer nombre no puede superar los 100 caracteres.")]
    public string PrimerNombre { get; init; } = string.Empty;

    /// <summary>
    /// Obtiene o establece el segundo nombre.
    /// </summary>
    [StringLength(100, ErrorMessage = "El segundo nombre no puede superar los 100 caracteres.")]
    public string? SegundoNombre { get; init; }

    /// <summary>
    /// Obtiene o establece el primer apellido.
    /// </summary>
    [Required(ErrorMessage = "El primer apellido es obligatorio.")]
    [StringLength(100, ErrorMessage = "El primer apellido no puede superar los 100 caracteres.")]
    public string PrimerApellido { get; init; } = string.Empty;

    /// <summary>
    /// Obtiene o establece el segundo apellido.
    /// </summary>
    [StringLength(100, ErrorMessage = "El segundo apellido no puede superar los 100 caracteres.")]
    public string? SegundoApellido { get; init; }

    /// <summary>
    /// Obtiene o establece el correo electrónico.
    /// </summary>
    [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
    [EmailAddress(ErrorMessage = "El correo electrónico no tiene un formato válido.")]
    [StringLength(254, ErrorMessage = "El correo electrónico no puede superar los 254 caracteres.")]
    public string CorreoElectronico { get; init; } = string.Empty;
}
