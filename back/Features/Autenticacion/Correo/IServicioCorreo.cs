using System.Collections.Generic;

namespace Runpd.Api.Features.Autenticacion.Correo;

/// <summary>
/// Envía los correos transaccionales del módulo de autenticación.
/// </summary>
public interface IServicioCorreo
{
    /// <summary>
    /// Envía al usuario el correo con su contraseña temporal.
    /// </summary>
    /// <param name="correoDestino">Correo electrónico del usuario.</param>
    /// <param name="primerNombre">Primer nombre del usuario, usado en el saludo.</param>
    /// <param name="contrasenaTemporal">Contraseña temporal en texto plano.</param>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    /// <exception cref="MailKit.Net.Smtp.SmtpCommandException">El servidor SMTP rechazó un comando.</exception>
    /// <exception cref="MailKit.Security.AuthenticationException">Las credenciales SMTP no son válidas.</exception>
    /// <exception cref="System.IO.IOException">No se pudo comunicar con el servidor SMTP.</exception>
    Task EnviarContrasenaTemporalAsync(
        string correoDestino,
        string primerNombre,
        string contrasenaTemporal,
        CancellationToken tokenCancelacion);

    /// <summary>
    /// Envía la notificación de una medida de descongestión a un despacho involucrado.
    /// </summary>
    /// <param name="correoDestino">Correo electrónico del administrador del despacho.</param>
    /// <param name="nombreDespacho">Nombre del despacho destinatario.</param>
    /// <param name="codigoDespacho">Código del despacho destinatario.</param>
    /// <param name="esDespachoDescongestión">Indica si el despacho es de descongestión.</param>
    /// <param name="datos">Datos de la medida y la participación del despacho.</param>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    Task EnviarNotificacionMedidaAsync(
        string correoDestino,
        string nombreDespacho,
        string codigoDespacho,
        bool esDespachoDescongestión,
        DatoNotificacionMedida datos,
        CancellationToken tokenCancelacion);
}

/// <summary>
/// Datos de una medida de descongestión y la participación de un despacho en su plan de distribución.
/// </summary>
/// <param name="ConsejoSeccional">Nombre del consejo seccional.</param>
/// <param name="AcuerdoNumero">Número del acuerdo.</param>
/// <param name="AcuerdoAnio">Año del acuerdo.</param>
/// <param name="AcuerdoArchivo">Nombre del archivo del acuerdo.</param>
/// <param name="ResolucionNumero">Número de la resolución, si existe.</param>
/// <param name="ResolucionAnio">Año de la resolución, si existe.</param>
/// <param name="ResolucionArchivo">Nombre del archivo de la resolución, si existe.</param>
/// <param name="FechaInicio">Inicio de la vigencia.</param>
/// <param name="FechaFin">Fin de la vigencia.</param>
/// <param name="Descripcion">Descripción u objeto de la medida.</param>
/// <param name="FechaEnvio">Fecha de envío de la notificación.</param>
/// <param name="Reenvio">Indica si es un reenvío.</param>
/// <param name="ProcesosEnvía">Lista de traslados que este despacho envía a otros despachos.</param>
/// <param name="ProcesosRecibe">Lista de traslados que este despacho recibe de otros despachos.</param>
public sealed record DatoNotificacionMedida(
    string ConsejoSeccional,
    string AcuerdoNumero,
    int AcuerdoAnio,
    string? AcuerdoArchivo,
    string? ResolucionNumero,
    int? ResolucionAnio,
    string? ResolucionArchivo,
    DateOnly FechaInicio,
    DateOnly FechaFin,
    string? Descripcion,
    DateTime? FechaEnvio,
    bool Reenvio,
    IReadOnlyList<TrasladoDespacho> ProcesosEnvía,
    IReadOnlyList<TrasladoDespacho> ProcesosRecibe);

/// <summary>
/// Un traslado de procesos de un despacho hacia otro dentro de la medida.
/// </summary>
/// <param name="DespachoOtro">El otro despacho involucrado en el traslado.</param>
/// <param name="Procesos">Cantidad de procesos autorizados.</param>
public sealed record TrasladoDespacho(
    string DespachoOtro,
    int Procesos);

