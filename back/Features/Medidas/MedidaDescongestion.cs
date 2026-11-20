namespace Runpd.Api.Features.Medidas;

/// <summary>
/// Representa una medida de descongestión materializada por un consejo seccional a partir de un acuerdo.
/// </summary>
public sealed class MedidaDescongestion
{
    private MedidaDescongestion()
    {
    }

    /// <summary>
    /// Crea una medida de descongestión con los datos del acuerdo y su vigencia.
    /// </summary>
    /// <param name="consejoSeccionalId">Consejo seccional que materializa la medida, tomado del usuario autenticado.</param>
    /// <param name="acuerdoNumero">Número del acuerdo del Consejo Superior de la Judicatura.</param>
    /// <param name="acuerdoAnio">Año de expedición del acuerdo.</param>
    /// <param name="acuerdoArchivo">Nombre del archivo del acuerdo guardado en la carpeta configurada.</param>
    /// <param name="fechaInicio">Inicio de la vigencia de la medida.</param>
    /// <param name="fechaFin">Fin de la vigencia de la medida.</param>
    /// <param name="creadoPorUsuarioId">Usuario que registra la medida.</param>
    /// <param name="descripcion">Descripción u objeto de la medida, opcional.</param>
    /// <param name="resolucionNumero">Número de la resolución de creación de despachos, opcional.</param>
    /// <param name="resolucionAnio">Año de la resolución de creación de despachos, opcional.</param>
    /// <param name="resolucionArchivo">Nombre del archivo de la resolución guardado en la carpeta configurada, opcional.</param>
    public MedidaDescongestion(
        Guid consejoSeccionalId,
        string acuerdoNumero,
        int acuerdoAnio,
        string acuerdoArchivo,
        DateOnly fechaInicio,
        DateOnly fechaFin,
        Guid creadoPorUsuarioId,
        string? descripcion = null,
        string? resolucionNumero = null,
        int? resolucionAnio = null,
        string? resolucionArchivo = null)
    {
        Id = Guid.NewGuid();
        ConsejoSeccionalId = consejoSeccionalId;
        AcuerdoNumero = acuerdoNumero;
        AcuerdoAnio = acuerdoAnio;
        AcuerdoArchivo = acuerdoArchivo;
        FechaInicio = fechaInicio;
        FechaFin = fechaFin;
        Descripcion = descripcion;
        ResolucionNumero = resolucionNumero;
        ResolucionAnio = resolucionAnio;
        ResolucionArchivo = resolucionArchivo;
        CreadoPorUsuarioId = creadoPorUsuarioId;
        FechaRegistroUtc = DateTime.UtcNow;
        Estado = "Creada";
    }

    /// <summary>
    /// Obtiene el identificador de la medida.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Obtiene el identificador del consejo seccional dueño de la medida.
    /// </summary>
    public Guid ConsejoSeccionalId { get; private set; }

    /// <summary>
    /// Obtiene el número del acuerdo. Es único junto con el año y el consejo.
    /// </summary>
    public string AcuerdoNumero { get; private set; } = string.Empty;

    /// <summary>
    /// Obtiene el año de expedición del acuerdo.
    /// </summary>
    public int AcuerdoAnio { get; private set; }

    /// <summary>
    /// Obtiene el nombre del archivo del acuerdo, guardado en la carpeta configurada en MEDIDAS_ARCHIVOS_RUTA.
    /// </summary>
    public string AcuerdoArchivo { get; private set; } = string.Empty;

    /// <summary>
    /// Obtiene la fecha de inicio de la vigencia.
    /// </summary>
    public DateOnly FechaInicio { get; private set; }

    /// <summary>
    /// Obtiene la fecha de fin de la vigencia. Siempre posterior a la fecha de inicio.
    /// </summary>
    public DateOnly FechaFin { get; private set; }

    /// <summary>
    /// Obtiene la descripción u objeto de la medida, si se registró.
    /// </summary>
    public string? Descripcion { get; private set; }

    /// <summary>
    /// Obtiene el número de la resolución de creación de despachos, si la medida la tiene.
    /// </summary>
    public string? ResolucionNumero { get; private set; }

    /// <summary>
    /// Obtiene el año de expedición de la resolución de creación de despachos, si la medida la tiene.
    /// </summary>
    public int? ResolucionAnio { get; private set; }

    /// <summary>
    /// Obtiene el nombre del archivo de la resolución, si la medida la tiene.
    /// </summary>
    public string? ResolucionArchivo { get; private set; }

    /// <summary>
    /// Obtiene la fecha de registro de la medida en UTC.
    /// </summary>
    public DateTime FechaRegistroUtc { get; private set; }

    /// <summary>
    /// Obtiene el identificador del usuario que registró la medida.
    /// </summary>
    public Guid CreadoPorUsuarioId { get; private set; }

    /// <summary>
    /// Actualiza los datos del acuerdo, la vigencia y la resolución. Los archivos y los hijos de la medida
    /// se gestionan en el servicio. No se puede editar una medida anulada: la regla la valida el servicio antes de llamar a este método.
    /// </summary>
    /// <param name="acuerdoNumero">Nuevo número del acuerdo.</param>
    /// <param name="acuerdoAnio">Nuevo año del acuerdo.</param>
    /// <param name="fechaInicio">Nueva fecha de inicio de la vigencia.</param>
    /// <param name="fechaFin">Nueva fecha de fin de la vigencia.</param>
    /// <param name="descripcion">Nueva descripción, o <see langword="null"/> para quitarla.</param>
    /// <param name="resolucionNumero">Nuevo número de resolución, o <see langword="null"/> para quitarlo.</param>
    /// <param name="resolucionAnio">Nuevo año de resolución, o <see langword="null"/> para quitarlo.</param>
    /// <param name="acuerdoArchivo">Nombre del nuevo archivo del acuerdo, o <see langword="null"/> para conservar el actual.</param>
    /// <param name="resolucionArchivo">Nombre del nuevo archivo de la resolución, o <see langword="null"/> para conservar el actual.</param>
    public void Actualizar(
        string acuerdoNumero,
        int acuerdoAnio,
        DateOnly fechaInicio,
        DateOnly fechaFin,
        string? descripcion,
        string? resolucionNumero,
        int? resolucionAnio,
        string? acuerdoArchivo = null,
        string? resolucionArchivo = null)
    {
        AcuerdoNumero = acuerdoNumero;
        AcuerdoAnio = acuerdoAnio;
        FechaInicio = fechaInicio;
        FechaFin = fechaFin;
        Descripcion = descripcion;
        ResolucionNumero = resolucionNumero;
        ResolucionAnio = resolucionAnio;

        if (acuerdoArchivo is not null)
        {
            AcuerdoArchivo = acuerdoArchivo;
        }

        if (resolucionArchivo is not null)
        {
            ResolucionArchivo = resolucionArchivo;
        }
    }

    /// <summary>
    /// Activa o inactiva la medida sin eliminar su registro.
    /// </summary>
    /// <param name="activo">Nuevo estado activo: <see langword="true"/> para activar, <see langword="false"/> para inactivar.</param>
    public void CambiarActivo(bool activo)
    {
        Activo = activo;
    }

    /// <summary>
    /// Marca la medida como notificada. Solo se puede aplicar una medida en estado "Creada".
    /// </summary>
    public void Notificar()
    {
        Estado = "Notificada";
    }

    /// <summary>
    /// Obtiene si la medida está activa. Una medida nueva empieza activa.
    /// </summary>
    public bool Activo { get; private set; } = true;

    /// <summary>
    /// Obtiene el estado de la medida: "Creada", "Notificada" o "Inactiva".
    /// Una medida nueva empieza en "Creada".
    /// </summary>
    public string Estado { get; private set; } = string.Empty;
}
