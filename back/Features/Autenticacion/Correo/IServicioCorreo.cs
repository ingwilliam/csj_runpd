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

    /// <summary>
    /// Envía al administrador del despacho destino la notificación de los procesos recibidos,
    /// con copia a los administradores del consejo seccional.
    /// </summary>
    /// <param name="correoDestino">Correo electrónico del administrador del despacho destino.</param>
    /// <param name="correosCopia">Correos del consejo seccional que reciben copia.</param>
    /// <param name="datos">Datos de la medida, los despachos y los procesos enviados.</param>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    Task EnviarNotificacionProcesosAsync(
        string correoDestino,
        IReadOnlyList<string> correosCopia,
        DatoNotificacionProcesos datos,
        CancellationToken tokenCancelacion);

    /// <summary>
    /// Envía a los administradores del sistema la solicitud de creación de un Administrador del Despacho.
    /// </summary>
    /// <param name="correosDestino">Correos de los administradores del sistema.</param>
    /// <param name="datos">Consejo, despacho y datos del solicitante.</param>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    Task EnviarSolicitudAdministradorDespachoAsync(
        IReadOnlyList<string> correosDestino,
        DatoSolicitudAdministradorDespacho datos,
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

/// <summary>
/// Datos de una medida y de los procesos enviados al despacho destino.
/// </summary>
/// <param name="ConsejoSeccional">Nombre del consejo seccional.</param>
/// <param name="AcuerdoNumero">Número del acuerdo.</param>
/// <param name="AcuerdoAnio">Año del acuerdo.</param>
/// <param name="ResolucionNumero">Número de la resolución, si existe.</param>
/// <param name="ResolucionAnio">Año de la resolución, si existe.</param>
/// <param name="FechaInicio">Inicio de la vigencia.</param>
/// <param name="FechaFin">Fin de la vigencia.</param>
/// <param name="FechaEnvio">Fecha y hora UTC del envío.</param>
/// <param name="NombreDespachoOrigen">Nombre del despacho origen.</param>
/// <param name="CodigoDespachoOrigen">Código del despacho origen.</param>
/// <param name="NombreAdministradorOrigen">Nombre del administrador del despacho origen.</param>
/// <param name="NombreDespachoDestino">Nombre del despacho destino.</param>
/// <param name="CodigoDespachoDestino">Código del despacho destino.</param>
/// <param name="NombreAdministradorDestino">Nombre del administrador del despacho destino.</param>
/// <param name="Nota">Nota opcional del despacho origen.</param>
/// <param name="Procesos">Procesos enviados.</param>
public sealed record DatoNotificacionProcesos(
    string ConsejoSeccional,
    string AcuerdoNumero,
    int AcuerdoAnio,
    string? ResolucionNumero,
    int? ResolucionAnio,
    DateOnly FechaInicio,
    DateOnly FechaFin,
    DateTime FechaEnvio,
    string NombreDespachoOrigen,
    string CodigoDespachoOrigen,
    string NombreAdministradorOrigen,
    string NombreDespachoDestino,
    string CodigoDespachoDestino,
    string NombreAdministradorDestino,
    string? Nota,
    IReadOnlyList<ProcesoNotificado> Procesos);

/// <summary>
/// Proceso incluido en la notificación de envío.
/// </summary>
/// <param name="Codigo">Número de radicación.</param>
/// <param name="EstadoProceso">Estado procesal actual.</param>
/// <param name="FechaUltimaActuacion">Fecha de la última actuación.</param>
/// <param name="LinkProceso">Enlace al expediente, si existe.</param>
/// <param name="Observaciones">Observaciones del despacho origen, si existen.</param>
/// <param name="Demandantes">Demandantes del proceso.</param>
/// <param name="Demandados">Demandados del proceso.</param>
public sealed record ProcesoNotificado(
    string Codigo,
    string EstadoProceso,
    DateOnly FechaUltimaActuacion,
    string? LinkProceso,
    string? Observaciones,
    IReadOnlyList<ParteNotificada> Demandantes,
    IReadOnlyList<ParteNotificada> Demandados);

/// <summary>
/// Parte de un proceso incluida en la notificación de envío.
/// </summary>
/// <param name="Nombre">Nombre completo o razón social.</param>
/// <param name="CorreoElectronico">Correo electrónico de la parte.</param>
public sealed record ParteNotificada(
    string Nombre,
    string CorreoElectronico);

/// <summary>
/// Datos de la solicitud de creación o cambio de un Administrador del Despacho.
/// </summary>
/// <param name="ConsejoSeccional">Nombre del consejo seccional.</param>
/// <param name="CodigoDespacho">Código del despacho.</param>
/// <param name="NombreDespacho">Nombre del despacho.</param>
/// <param name="NombreSolicitante">Nombre del administrador del consejo que solicita.</param>
/// <param name="CorreoSolicitante">Correo del administrador del consejo que solicita.</param>
/// <param name="EsCambio">Indica si la solicitud es de cambio de administrador.</param>
/// <param name="NombreAdministradorActual">Nombre del administrador actual, si existe.</param>
/// <param name="CorreoAdministradorActual">Correo del administrador actual, si existe.</param>
/// <param name="AdministradorActualActivo">Indica si el administrador actual está activo.</param>
/// <param name="NombreNuevoAdministrador">Nombre completo propuesto para el nuevo administrador.</param>
/// <param name="CorreoNuevoAdministrador">Correo propuesto para el nuevo administrador.</param>
/// <param name="CorreoNuevoYaExiste">Indica si el correo propuesto ya pertenece a un usuario.</param>
/// <param name="FechaSolicitud">Fecha y hora UTC de la solicitud.</param>
public sealed record DatoSolicitudAdministradorDespacho(
    string ConsejoSeccional,
    string CodigoDespacho,
    string NombreDespacho,
    string NombreSolicitante,
    string CorreoSolicitante,
    bool EsCambio,
    string? NombreAdministradorActual,
    string? CorreoAdministradorActual,
    bool? AdministradorActualActivo,
    string NombreNuevoAdministrador,
    string CorreoNuevoAdministrador,
    bool CorreoNuevoYaExiste,
    DateTime FechaSolicitud);

