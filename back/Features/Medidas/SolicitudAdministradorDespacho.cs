namespace Runpd.Api.Features.Medidas;

/// <summary>
/// Registra una solicitud de creación o cambio del administrador de un despacho.
/// </summary>
public sealed class SolicitudAdministradorDespacho
{
    private SolicitudAdministradorDespacho()
    {
    }

    /// <summary>
    /// Crea una solicitud con los datos propuestos para el nuevo administrador.
    /// </summary>
    /// <param name="despachoId">Despacho que necesita el administrador.</param>
    /// <param name="consejoSeccionalId">Consejo seccional al que pertenece el despacho.</param>
    /// <param name="tipo">Tipo de solicitud: creación o cambio.</param>
    /// <param name="solicitanteUsuarioId">Usuario del consejo que solicita.</param>
    /// <param name="administradorActualUsuarioId">Usuario asignado actualmente, si existe.</param>
    /// <param name="nuevoPrimerNombre">Primer nombre propuesto.</param>
    /// <param name="nuevoSegundoNombre">Segundo nombre propuesto, si existe.</param>
    /// <param name="nuevoPrimerApellido">Primer apellido propuesto.</param>
    /// <param name="nuevoSegundoApellido">Segundo apellido propuesto, si existe.</param>
    /// <param name="nuevoCorreoElectronico">Correo propuesto.</param>
    public SolicitudAdministradorDespacho(
        Guid despachoId,
        Guid consejoSeccionalId,
        TipoSolicitudAdministrador tipo,
        Guid solicitanteUsuarioId,
        Guid? administradorActualUsuarioId,
        string nuevoPrimerNombre,
        string? nuevoSegundoNombre,
        string nuevoPrimerApellido,
        string? nuevoSegundoApellido,
        string nuevoCorreoElectronico)
    {
        Id = Guid.NewGuid();
        DespachoId = despachoId;
        ConsejoSeccionalId = consejoSeccionalId;
        Tipo = tipo;
        SolicitanteUsuarioId = solicitanteUsuarioId;
        AdministradorActualUsuarioId = administradorActualUsuarioId;
        NuevoPrimerNombre = nuevoPrimerNombre;
        NuevoSegundoNombre = nuevoSegundoNombre;
        NuevoPrimerApellido = nuevoPrimerApellido;
        NuevoSegundoApellido = nuevoSegundoApellido;
        NuevoCorreoElectronico = nuevoCorreoElectronico;
        CorreoEnviado = false;
        FechaCreacionUtc = DateTime.UtcNow;
    }

    /// <summary>Identificador de la solicitud.</summary>
    public Guid Id { get; private set; }

    /// <summary>Despacho que necesita el administrador.</summary>
    public Guid DespachoId { get; private set; }

    /// <summary>Consejo seccional del despacho.</summary>
    public Guid ConsejoSeccionalId { get; private set; }

    /// <summary>Tipo de solicitud.</summary>
    public TipoSolicitudAdministrador Tipo { get; private set; }

    /// <summary>Usuario del consejo que solicita.</summary>
    public Guid SolicitanteUsuarioId { get; private set; }

    /// <summary>Usuario asignado actualmente, si existe.</summary>
    public Guid? AdministradorActualUsuarioId { get; private set; }

    /// <summary>Primer nombre propuesto.</summary>
    public string NuevoPrimerNombre { get; private set; } = string.Empty;

    /// <summary>Segundo nombre propuesto, si existe.</summary>
    public string? NuevoSegundoNombre { get; private set; }

    /// <summary>Primer apellido propuesto.</summary>
    public string NuevoPrimerApellido { get; private set; } = string.Empty;

    /// <summary>Segundo apellido propuesto, si existe.</summary>
    public string? NuevoSegundoApellido { get; private set; }

    /// <summary>Correo propuesto.</summary>
    public string NuevoCorreoElectronico { get; private set; } = string.Empty;

    /// <summary>Indica si el correo de la solicitud se envió correctamente.</summary>
    public bool CorreoEnviado { get; private set; }

    /// <summary>Fecha de creación de la solicitud en UTC.</summary>
    public DateTime FechaCreacionUtc { get; private set; }

    /// <summary>Marca la solicitud como enviada por correo.</summary>
    public void MarcarCorreoEnviado()
    {
        CorreoEnviado = true;
    }
}
