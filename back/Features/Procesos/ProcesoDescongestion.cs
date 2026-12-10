namespace Runpd.Api.Features.Procesos;

/// <summary>
/// Representa un proceso registrado por el despacho origen dentro de una distribución de una medida.
/// </summary>
public sealed class ProcesoDescongestion
{
    private ProcesoDescongestion()
    {
    }

    /// <summary>
    /// Crea un proceso pendiente de envío asociado a una distribución origen-destino.
    /// </summary>
    /// <param name="medidaId">Medida de descongestión a la que pertenece.</param>
    /// <param name="distribucionId">Distribución origen-destino que autoriza el traslado.</param>
    /// <param name="codigo">Número de radicación de 23 dígitos.</param>
    /// <param name="estadoProceso">Estado procesal actual del proceso.</param>
    /// <param name="fechaUltimaActuacion">Fecha de la última actuación registrada en el origen.</param>
    /// <param name="linkProceso">Enlace al expediente en línea, si existe.</param>
    /// <param name="observaciones">Observaciones del despacho origen, si existen.</param>
    public ProcesoDescongestion(
        Guid medidaId,
        Guid distribucionId,
        string codigo,
        string estadoProceso,
        DateOnly fechaUltimaActuacion,
        string? linkProceso,
        string? observaciones)
    {
        Id = Guid.NewGuid();
        MedidaId = medidaId;
        DistribucionId = distribucionId;
        Codigo = codigo;
        EstadoProceso = estadoProceso;
        FechaUltimaActuacion = fechaUltimaActuacion;
        LinkProceso = linkProceso;
        Observaciones = observaciones;
        EstadoEnvio = EstadosEnvioProceso.Pendiente;
        Activo = true;
        FechaCreacionUtc = DateTime.UtcNow;
    }

    /// <summary>
    /// Obtiene el identificador del proceso.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Obtiene el identificador de la medida de descongestión.
    /// </summary>
    public Guid MedidaId { get; private set; }

    /// <summary>
    /// Obtiene el identificador de la distribución origen-destino.
    /// </summary>
    public Guid DistribucionId { get; private set; }

    /// <summary>
    /// Obtiene el número de radicación del proceso.
    /// </summary>
    public string Codigo { get; private set; } = string.Empty;

    /// <summary>
    /// Obtiene el estado procesal actual.
    /// </summary>
    public string EstadoProceso { get; private set; } = string.Empty;

    /// <summary>
    /// Obtiene la fecha de la última actuación en el despacho origen.
    /// </summary>
    public DateOnly FechaUltimaActuacion { get; private set; }

    /// <summary>
    /// Obtiene el enlace al expediente en línea, si existe.
    /// </summary>
    public string? LinkProceso { get; private set; }

    /// <summary>
    /// Obtiene las observaciones del despacho origen, si existen.
    /// </summary>
    public string? Observaciones { get; private set; }

    /// <summary>
    /// Obtiene el estado de envío: Pendiente o Enviado.
    /// </summary>
    public string EstadoEnvio { get; private set; } = string.Empty;

    /// <summary>
    /// Obtiene la fecha y hora UTC del envío al despacho destino, si ya se envió.
    /// </summary>
    public DateTime? FechaEnvioUtc { get; private set; }

    /// <summary>
    /// Obtiene el usuario que realizó el envío, si ya se envió.
    /// </summary>
    public Guid? EnviadoPorUsuarioId { get; private set; }

    /// <summary>
    /// Obtiene la nota enviada al despacho destino, si existe.
    /// </summary>
    public string? NotaEnvio { get; private set; }

    /// <summary>
    /// Obtiene si el proceso está activo. Los procesos eliminados se conservan como inactivos.
    /// </summary>
    public bool Activo { get; private set; }

    /// <summary>
    /// Obtiene la fecha de creación del registro en UTC.
    /// </summary>
    public DateTime FechaCreacionUtc { get; private set; }

    /// <summary>
    /// Obtiene las partes del proceso (demandantes y demandados).
    /// </summary>
    public ICollection<ProcesoParte> Partes { get; private set; } = new List<ProcesoParte>();

    /// <summary>
    /// Actualiza los datos editables del proceso. Solo se aplica a procesos pendientes.
    /// </summary>
    /// <param name="estadoProceso">Nuevo estado procesal.</param>
    /// <param name="fechaUltimaActuacion">Nueva fecha de última actuación.</param>
    /// <param name="linkProceso">Nuevo enlace, o <see langword="null"/> para quitarlo.</param>
    /// <param name="observaciones">Nuevas observaciones, o <see langword="null"/> para quitarlas.</param>
    public void Actualizar(
        string estadoProceso,
        DateOnly fechaUltimaActuacion,
        string? linkProceso,
        string? observaciones)
    {
        EstadoProceso = estadoProceso;
        FechaUltimaActuacion = fechaUltimaActuacion;
        LinkProceso = linkProceso;
        Observaciones = observaciones;
    }

    /// <summary>
    /// Marca el proceso como enviado al despacho destino.
    /// </summary>
    /// <param name="usuarioId">Usuario que realiza el envío.</param>
    /// <param name="notaEnvio">Nota opcional para el despacho destino.</param>
    /// <param name="fechaEnvioUtc">Fecha y hora UTC del envío.</param>
    public void MarcarEnviado(Guid usuarioId, string? notaEnvio, DateTime fechaEnvioUtc)
    {
        EstadoEnvio = EstadosEnvioProceso.Enviado;
        FechaEnvioUtc = fechaEnvioUtc;
        EnviadoPorUsuarioId = usuarioId;
        NotaEnvio = notaEnvio;
    }

    /// <summary>
    /// Marca el proceso como inactivo sin borrar su registro ni sus partes.
    /// </summary>
    public void Desactivar()
    {
        Activo = false;
    }
}
