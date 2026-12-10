using System.ComponentModel.DataAnnotations;

namespace Runpd.Api.Features.Procesos.Contracts;

/// <summary>
/// Representa una parte (demandante o demandado) enviada al registrar o editar un proceso.
/// </summary>
public sealed class ParteProcesoRequest
{
    /// <summary>
    /// Obtiene o establece el tipo de persona: Natural o Juridica.
    /// </summary>
    [Required(ErrorMessage = "El tipo de persona es obligatorio.")]
    [StringLength(20, ErrorMessage = "El tipo de persona no puede superar los 20 caracteres.")]
    public string TipoPersona { get; init; } = string.Empty;

    /// <summary>
    /// Obtiene o establece el primer nombre. Obligatorio para persona natural.
    /// </summary>
    [StringLength(80, ErrorMessage = "El primer nombre no puede superar los 80 caracteres.")]
    public string? PrimerNombre { get; init; }

    /// <summary>
    /// Obtiene o establece el segundo nombre. Opcional para persona natural.
    /// </summary>
    [StringLength(80, ErrorMessage = "El segundo nombre no puede superar los 80 caracteres.")]
    public string? SegundoNombre { get; init; }

    /// <summary>
    /// Obtiene o establece el primer apellido. Obligatorio para persona natural.
    /// </summary>
    [StringLength(80, ErrorMessage = "El primer apellido no puede superar los 80 caracteres.")]
    public string? PrimerApellido { get; init; }

    /// <summary>
    /// Obtiene o establece el segundo apellido. Opcional para persona natural.
    /// </summary>
    [StringLength(80, ErrorMessage = "El segundo apellido no puede superar los 80 caracteres.")]
    public string? SegundoApellido { get; init; }

    /// <summary>
    /// Obtiene o establece la razón social. Obligatoria para persona jurídica.
    /// </summary>
    [StringLength(200, ErrorMessage = "La razón social no puede superar los 200 caracteres.")]
    public string? RazonSocial { get; init; }

    /// <summary>
    /// Obtiene o establece el correo electrónico de la parte.
    /// </summary>
    [Required(ErrorMessage = "El correo electrónico de la parte es obligatorio.")]
    [EmailAddress(ErrorMessage = "El correo electrónico de la parte no es válido.")]
    [StringLength(254, ErrorMessage = "El correo electrónico no puede superar los 254 caracteres.")]
    public string CorreoElectronico { get; init; } = string.Empty;
}
