namespace Runpd.Api.Features.Procesos;

/// <summary>
/// Representa una parte (demandante o demandado) de un proceso de descongestión.
/// </summary>
public sealed class ProcesoParte
{
    private ProcesoParte()
    {
    }

    /// <summary>
    /// Crea una parte de un proceso.
    /// </summary>
    /// <param name="procesoId">Proceso al que pertenece la parte.</param>
    /// <param name="orden">Orden de presentación dentro del rol.</param>
    /// <param name="rol">Demandante o Demandado.</param>
    /// <param name="tipoPersona">Natural o Juridica.</param>
    /// <param name="primerNombre">Primer nombre, solo para persona natural.</param>
    /// <param name="segundoNombre">Segundo nombre, solo para persona natural.</param>
    /// <param name="primerApellido">Primer apellido, solo para persona natural.</param>
    /// <param name="segundoApellido">Segundo apellido, solo para persona natural.</param>
    /// <param name="razonSocial">Razón social, solo para persona jurídica.</param>
    /// <param name="correoElectronico">Correo electrónico de la parte.</param>
    public ProcesoParte(
        Guid procesoId,
        int orden,
        string rol,
        string tipoPersona,
        string? primerNombre,
        string? segundoNombre,
        string? primerApellido,
        string? segundoApellido,
        string? razonSocial,
        string correoElectronico)
    {
        Id = Guid.NewGuid();
        ProcesoId = procesoId;
        Orden = orden;
        Rol = rol;
        TipoPersona = tipoPersona;
        PrimerNombre = primerNombre;
        SegundoNombre = segundoNombre;
        PrimerApellido = primerApellido;
        SegundoApellido = segundoApellido;
        RazonSocial = razonSocial;
        CorreoElectronico = correoElectronico;
    }

    /// <summary>
    /// Obtiene el identificador de la parte.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Obtiene el identificador del proceso al que pertenece.
    /// </summary>
    public Guid ProcesoId { get; private set; }

    /// <summary>
    /// Obtiene el orden de presentación dentro del rol.
    /// </summary>
    public int Orden { get; private set; }

    /// <summary>
    /// Obtiene el rol de la parte: Demandante o Demandado.
    /// </summary>
    public string Rol { get; private set; } = string.Empty;

    /// <summary>
    /// Obtiene el tipo de persona: Natural o Juridica.
    /// </summary>
    public string TipoPersona { get; private set; } = string.Empty;

    /// <summary>
    /// Obtiene el primer nombre, solo para persona natural.
    /// </summary>
    public string? PrimerNombre { get; private set; }

    /// <summary>
    /// Obtiene el segundo nombre, solo para persona natural.
    /// </summary>
    public string? SegundoNombre { get; private set; }

    /// <summary>
    /// Obtiene el primer apellido, solo para persona natural.
    /// </summary>
    public string? PrimerApellido { get; private set; }

    /// <summary>
    /// Obtiene el segundo apellido, solo para persona natural.
    /// </summary>
    public string? SegundoApellido { get; private set; }

    /// <summary>
    /// Obtiene la razón social, solo para persona jurídica.
    /// </summary>
    public string? RazonSocial { get; private set; }

    /// <summary>
    /// Obtiene el correo electrónico de la parte.
    /// </summary>
    public string CorreoElectronico { get; private set; } = string.Empty;
}
