using System.Net;
using System.Reflection;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace Runpd.Api.Features.Autenticacion.Correo;

/// <summary>
/// Envía correos a través de un servidor SMTP usando MailKit.
/// </summary>
public sealed class ServicioCorreoSmtp : IServicioCorreo
{
    private const string AsuntoContrasenaTemporal = "Contraseña temporal de RUNPD";
    private const string AsuntoNotificacionMedida = "Notificación de Medida de Descongestión - RUNPD";
    private const string AsuntoNotificacionProcesos = "Procesos recibidos por medida de descongestión - RUNPD";
    private const string AsuntoSolicitudAdministrador = "Solicitud de creación de Administrador del Despacho - RUNPD";
    private const string AsuntoSolicitudCambioAdministrador = "Solicitud de cambio de administrador del despacho - RUNPD";
    private const string NombrePlantillaContrasena = "Plantillas.contrasena-temporal.html";
    private const string NombrePlantillaNotificacion = "Plantillas.notificacion-medida.html";
    private const string NombrePlantillaNotificacionProcesos = "Plantillas.notificacion-procesos.html";
    private const string NombrePlantillaSolicitudAdministrador = "Plantillas.solicitud-administrador-despacho.html";
    private const string NombrePlantillaLayout = "Plantillas.layout-correo.html";
    private const string NombreLogo = "Plantillas.RUNPD.png";
    private const string IdentificadorLogo = "logo-runpd";
    private const string MarcadorNombre = "{{NOMBRE}}";
    private const string MarcadorContrasenaTemporal = "{{CONTRASENA_TEMPORAL}}";

    private readonly SmtpSettings _configuracion;

    /// <summary>
    /// Inicializa el servicio con la configuración del servidor SMTP.
    /// </summary>
    /// <param name="configuracion">Servidor, credenciales y remitente del correo.</param>
    public ServicioCorreoSmtp(SmtpSettings configuracion)
    {
        _configuracion = configuracion;
    }

    /// <summary>
    /// Construye el mensaje con la plantilla y lo envía al usuario.
    /// </summary>
    /// <param name="correoDestino">Correo electrónico del usuario.</param>
    /// <param name="primerNombre">Primer nombre del usuario, usado en el saludo.</param>
    /// <param name="contrasenaTemporal">Contraseña temporal en texto plano.</param>
    /// <param name="tokenCancelacion">Token para cancelar el envío.</param>
    /// <exception cref="MailKit.Net.Smtp.SmtpCommandException">El servidor SMTP rechazó un comando.</exception>
    /// <exception cref="MailKit.Security.AuthenticationException">Las credenciales SMTP no son válidas.</exception>
    /// <exception cref="System.IO.IOException">No se pudo comunicar con el servidor SMTP.</exception>
    public async Task EnviarContrasenaTemporalAsync(
        string correoDestino,
        string primerNombre,
        string contrasenaTemporal,
        CancellationToken tokenCancelacion)
    {
        // Paso 1: construir el mensaje con la plantilla y el logo embebido.
        var mensaje = ConstruirMensajeContrasena(correoDestino, primerNombre, contrasenaTemporal);

        // Paso 2: conectar, autenticar si hay credenciales, enviar y cerrar la sesión.
        await EnviarMensajeAsync(mensaje, tokenCancelacion);
    }

    /// <summary>
    /// Construye el mensaje de notificación de medida y lo envía al despacho destinatario.
    /// </summary>
    /// <param name="correoDestino">Correo electrónico del administrador del despacho.</param>
    /// <param name="nombreDespacho">Nombre del despacho destinatario.</param>
    /// <param name="codigoDespacho">Código del despacho destinatario.</param>
    /// <param name="esDespachoDescongestión">Indica si el despacho es de descongestión.</param>
    /// <param name="datos">Datos de la medida y la participación del despacho.</param>
    /// <param name="tokenCancelacion">Token para cancelar el envío.</param>
    public async Task EnviarNotificacionMedidaAsync(
        string correoDestino,
        string nombreDespacho,
        string codigoDespacho,
        bool esDespachoDescongestión,
        DatoNotificacionMedida datos,
        CancellationToken tokenCancelacion)
    {
        // Paso 1: construir el mensaje con la plantilla y el logo embebido.
        var mensaje = ConstruirMensajeNotificacion(
            correoDestino,
            nombreDespacho,
            codigoDespacho,
            esDespachoDescongestión,
            datos);

        // Paso 2: conectar, autenticar si hay credenciales, enviar y cerrar la sesión.
        await EnviarMensajeAsync(mensaje, tokenCancelacion);
    }

    /// <summary>
    /// Construye el mensaje de procesos recibidos y lo envía al despacho destino con copia al consejo.
    /// </summary>
    /// <param name="correoDestino">Correo electrónico del administrador del despacho destino.</param>
    /// <param name="correosCopia">Correos del consejo seccional que reciben copia.</param>
    /// <param name="datos">Datos de la medida, los despachos y los procesos enviados.</param>
    /// <param name="tokenCancelacion">Token para cancelar el envío.</param>
    public async Task EnviarNotificacionProcesosAsync(
        string correoDestino,
        IReadOnlyList<string> correosCopia,
        DatoNotificacionProcesos datos,
        CancellationToken tokenCancelacion)
    {
        var mensaje = ConstruirMensajeNotificacionProcesos(correoDestino, correosCopia, datos);
        await EnviarMensajeAsync(mensaje, tokenCancelacion);
    }

    /// <summary>
    /// Construye la solicitud de creación de un Administrador del Despacho y la envía
    /// a los administradores del sistema indicados.
    /// </summary>
    /// <param name="correosDestino">Correos de los administradores del sistema.</param>
    /// <param name="datos">Consejo, despacho y datos del solicitante.</param>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    public async Task EnviarSolicitudAdministradorDespachoAsync(
        IReadOnlyList<string> correosDestino,
        DatoSolicitudAdministradorDespacho datos,
        CancellationToken tokenCancelacion)
    {
        var mensaje = ConstruirMensajeSolicitudAdministrador(correosDestino, datos);
        await EnviarMensajeAsync(mensaje, tokenCancelacion);
    }

    /// <summary>
    /// Conecta, autentica si hay credenciales, envía el mensaje y cierra la sesión SMTP.
    /// </summary>
    private async Task EnviarMensajeAsync(MimeMessage mensaje, CancellationToken tokenCancelacion)
    {
        using var cliente = new SmtpClient();
        var opcionesSeguridad = _configuracion.EnableSsl
            ? SecureSocketOptions.StartTls
            : SecureSocketOptions.None;
        await cliente.ConnectAsync(_configuracion.Host, _configuracion.Port, opcionesSeguridad, tokenCancelacion);

        if (!string.IsNullOrWhiteSpace(_configuracion.User))
        {
            await cliente.AuthenticateAsync(_configuracion.User, _configuracion.Password, tokenCancelacion);
        }

        await cliente.SendAsync(mensaje, tokenCancelacion);
        await cliente.DisconnectAsync(true, tokenCancelacion);
    }

    /// <summary>
    /// Crea el mensaje MIME de contraseña temporal con el HTML de la plantilla y el logo como recurso vinculado.
    /// </summary>
    private MimeMessage ConstruirMensajeContrasena(string correoDestino, string primerNombre, string contrasenaTemporal)
    {
        var mensaje = new MimeMessage();
        mensaje.From.Add(MailboxAddress.Parse(_configuracion.From));
        mensaje.To.Add(MailboxAddress.Parse(correoDestino));
        mensaje.Subject = AsuntoContrasenaTemporal;

        var cuerpo = new BodyBuilder
        {
            HtmlBody = ObtenerHtmlContrasena(primerNombre, contrasenaTemporal),
        };

        // El logo se adjunta con un Content-ID para que la plantilla lo muestre con cid:logo-runpd.
        var logo = cuerpo.LinkedResources.Add(
            "RUNPD.png",
            ObtenerRecurso(NombreLogo),
            ContentType.Parse("image/png"));
        logo.ContentId = IdentificadorLogo;

        mensaje.Body = cuerpo.ToMessageBody();
        return mensaje;
    }

    /// <summary>
    /// Crea el mensaje MIME de notificación de medida con el HTML de la plantilla y el logo como recurso vinculado.
    /// </summary>
    private MimeMessage ConstruirMensajeNotificacion(
        string correoDestino,
        string nombreDespacho,
        string codigoDespacho,
        bool esDespachoDescongestión,
        DatoNotificacionMedida datos)
    {
        var mensaje = new MimeMessage();
        mensaje.From.Add(MailboxAddress.Parse(_configuracion.From));
        mensaje.To.Add(MailboxAddress.Parse(correoDestino));
        mensaje.Subject = AsuntoNotificacionMedida;

        var cuerpo = new BodyBuilder
        {
            HtmlBody = ObtenerHtmlNotificacion(nombreDespacho, codigoDespacho, esDespachoDescongestión, datos),
        };

        // El logo se adjunta con un Content-ID para que la plantilla lo muestre con cid:logo-runpd.
        var logo = cuerpo.LinkedResources.Add(
            "RUNPD.png",
            ObtenerRecurso(NombreLogo),
            ContentType.Parse("image/png"));
        logo.ContentId = IdentificadorLogo;

        mensaje.Body = cuerpo.ToMessageBody();
        return mensaje;
    }

    /// <summary>
    /// Crea el mensaje MIME de procesos recibidos con el HTML de la plantilla y el logo como recurso vinculado.
    /// </summary>
    private MimeMessage ConstruirMensajeNotificacionProcesos(
        string correoDestino,
        IReadOnlyList<string> correosCopia,
        DatoNotificacionProcesos datos)
    {
        var mensaje = new MimeMessage();
        mensaje.From.Add(MailboxAddress.Parse(_configuracion.From));
        mensaje.To.Add(MailboxAddress.Parse(correoDestino));
        mensaje.Subject = AsuntoNotificacionProcesos;

        foreach (var correoCopia in correosCopia
            .Where(correo => !string.IsNullOrWhiteSpace(correo))
            .Where(correo => !string.Equals(correo, correoDestino, StringComparison.OrdinalIgnoreCase))
            .Distinct(StringComparer.OrdinalIgnoreCase))
        {
            mensaje.Cc.Add(MailboxAddress.Parse(correoCopia));
        }

        var cuerpo = new BodyBuilder
        {
            HtmlBody = ObtenerHtmlNotificacionProcesos(datos, correosCopia),
        };

        var logo = cuerpo.LinkedResources.Add(
            "RUNPD.png",
            ObtenerRecurso(NombreLogo),
            ContentType.Parse("image/png"));
        logo.ContentId = IdentificadorLogo;

        mensaje.Body = cuerpo.ToMessageBody();
        return mensaje;
    }

    /// <summary>
    /// Rellena la plantilla de notificación de procesos con los datos de la medida y del envío.
    /// </summary>
    private static string ObtenerHtmlNotificacionProcesos(
        DatoNotificacionProcesos datos,
        IReadOnlyList<string> correosCopia)
    {
        using var lector = new StreamReader(ObtenerRecurso(NombrePlantillaNotificacionProcesos));
        var html = lector.ReadToEnd();

        var fechaEnvio = datos.FechaEnvio.ToString("yyyy-MM-dd");
        var acuerdo = $"Acuerdo {datos.AcuerdoNumero} de {datos.AcuerdoAnio}";
        var resolucion = string.IsNullOrWhiteSpace(datos.ResolucionNumero)
            ? "No aplica"
            : $"Resolución {datos.ResolucionNumero} de {datos.ResolucionAnio}";
        var vigencia = $"{datos.FechaInicio.Day:D2}/{datos.FechaInicio.Month:D2}/{datos.FechaInicio.Year} al {datos.FechaFin.Day:D2}/{datos.FechaFin.Month:D2}/{datos.FechaFin.Year}";
        var copia = correosCopia.Count == 0
            ? "Sin copia al consejo seccional"
            : $"CC: {string.Join(", ", correosCopia.Select(EscapeHtml))}";

        var filasProcesos = new System.Text.StringBuilder();
        foreach (var proceso in datos.Procesos)
        {
            var demandantes = string.Join(
                ", ",
                proceso.Demandantes.Select(parte => $"{parte.Nombre} ({parte.CorreoElectronico})"));
            var demandados = string.Join(
                ", ",
                proceso.Demandados.Select(parte => $"{parte.Nombre} ({parte.CorreoElectronico})"));
            var enlace = string.IsNullOrWhiteSpace(proceso.LinkProceso)
                ? "<span style=\"color: #94a3b8;\">—</span>"
                : $"<a href=\"{EscapeHtml(proceso.LinkProceso)}\" target=\"_blank\" rel=\"noopener\" style=\"color: #1e3a6b; font-weight: 600;\">Abrir</a>";
            var fechaActuacion = $"{proceso.FechaUltimaActuacion.Day:D2}/{proceso.FechaUltimaActuacion.Month:D2}/{proceso.FechaUltimaActuacion.Year}";
            var observaciones = string.IsNullOrWhiteSpace(proceso.Observaciones)
                ? string.Empty
                : $"<div style=\"margin-top: 3px; color: #64748b;\">{EscapeHtml(proceso.Observaciones)}</div>";

            filasProcesos.Append($@"
                <tr>
                    <td style=""padding: 10px; border-bottom: 1px solid #e2e8f0; font-family: monospace; font-weight: 700; color: #1e3a6b; white-space: nowrap;"">{EscapeHtml(proceso.Codigo)}</td>
                    <td style=""padding: 10px; border-bottom: 1px solid #e2e8f0; font-size: 12px;"">
                        <div><strong>Dte.</strong> {EscapeHtml(demandantes)}</div>
                        <div style=""margin-top: 3px;""><strong>Ddo.</strong> {EscapeHtml(demandados)}</div>
                    </td>
                    <td style=""padding: 10px; border-bottom: 1px solid #e2e8f0; font-size: 12px;"">{EscapeHtml(proceso.EstadoProceso)}{observaciones}</td>
                    <td style=""padding: 10px; border-bottom: 1px solid #e2e8f0; font-size: 12px; white-space: nowrap;"">{fechaActuacion}</td>
                    <td style=""padding: 10px; border-bottom: 1px solid #e2e8f0; font-size: 12px; text-align: center;"">{enlace}</td>
                </tr>");
        }

        var nota = string.IsNullOrWhiteSpace(datos.Nota)
            ? string.Empty
            : $@"<div style=""background-color: #f0f9ff; border: 1px solid #bae6fd; color: #0c4a6e; border-radius: 6px; padding: 10px 14px; font-size: 13px; margin-bottom: 20px;"">
                    <strong>Nota del despacho origen:</strong> {EscapeHtml(datos.Nota)}
                </div>";

        html = html.Replace("{{NOMBRE_ADMIN_DESTINO}}", EscapeHtml(datos.NombreAdministradorDestino));
        html = html.Replace("{{NOMBRE_DESPACHO_DESTINO}}", EscapeHtml(datos.NombreDespachoDestino));
        html = html.Replace("{{CODIGO_DESPACHO_DESTINO}}", EscapeHtml(datos.CodigoDespachoDestino));
        html = html.Replace("{{NOMBRE_DESPACHO_ORIGEN}}", EscapeHtml(datos.NombreDespachoOrigen));
        html = html.Replace("{{CODIGO_DESPACHO_ORIGEN}}", EscapeHtml(datos.CodigoDespachoOrigen));
        html = html.Replace("{{NOMBRE_ADMIN_ORIGEN}}", EscapeHtml(datos.NombreAdministradorOrigen));
        html = html.Replace("{{ACUERDO}}", EscapeHtml(acuerdo));
        html = html.Replace("{{RESOLUCION}}", EscapeHtml(resolucion));
        html = html.Replace("{{CONSEJO_SECCIONAL}}", EscapeHtml(datos.ConsejoSeccional));
        html = html.Replace("{{VIGENCIA}}", EscapeHtml(vigencia));
        html = html.Replace("{{FECHA_ENVIO}}", fechaEnvio);
        html = html.Replace("{{COPIA}}", copia);
        html = html.Replace("{{TOTAL_PROCESOS}}", datos.Procesos.Count.ToString());
        html = html.Replace("{{NOTA}}", nota);
        html = html.Replace("{{FILAS_PROCESOS}}", filasProcesos.ToString());

        return ConstruirHtmlCorreo(
            "Procesos recibidos por medida de descongestión - RUNPD",
            html);
    }

    /// <summary>
    /// Rellena la plantilla de contraseña temporal con el nombre y la contraseña, escapando ambos valores.
    /// </summary>
    private static string ObtenerHtmlContrasena(string primerNombre, string contrasenaTemporal)
    {
        using var lector = new StreamReader(ObtenerRecurso(NombrePlantillaContrasena));
        var html = lector.ReadToEnd();

        // La contraseña se reemplaza primero: su alfabeto no contiene llaves, así que nunca
        // puede formar un marcador de otro dato.
        var contenido = html
            .Replace(MarcadorContrasenaTemporal, WebUtility.HtmlEncode(contrasenaTemporal))
            .Replace(MarcadorNombre, WebUtility.HtmlEncode(primerNombre));

        return ConstruirHtmlCorreo(
            "Contraseña temporal - RUNPD",
            contenido);
    }

    /// <summary>
    /// Rellena la plantilla de notificación de medida con los datos del despacho y la medida.
    /// </summary>
    private static string ObtenerHtmlNotificacion(
        string nombreDespacho,
        string codigoDespacho,
        bool esDespachoDescongestión,
        DatoNotificacionMedida datos)
    {
        using var lector = new StreamReader(ObtenerRecurso(NombrePlantillaNotificacion));
        var html = lector.ReadToEnd();

        var fechaEnvio = datos.FechaEnvio ?? DateTime.UtcNow;
        var fechaStr = fechaEnvio.ToString("yyyy-MM-dd");
        var acuerdo = $"Acuerdo {datos.AcuerdoNumero} de {datos.AcuerdoAnio}";
        var fechaInicioStr = $"{datos.FechaInicio.Day:D2}/{datos.FechaInicio.Month:D2}/{datos.FechaInicio.Year}";
        var fechaFinStr = $"{datos.FechaFin.Day:D2}/{datos.FechaFin.Month:D2}/{datos.FechaFin.Year}";

        var totalEnvia = datos.ProcesosEnvía.Sum(t => t.Procesos);
        var totalRecibe = datos.ProcesosRecibe.Sum(t => t.Procesos);

        // Construir filas del plan de participación
        var filasPlan = new System.Text.StringBuilder();
        foreach (var envia in datos.ProcesosEnvía)
        {
            filasPlan.Append(@$"<tr>
                    <td style=""padding: 10px; border-bottom: 1px solid #e2e8f0; font-size: 12px; font-weight: 600; white-space: nowrap;"">📤 Trasladará</td>
                    <td style=""padding: 10px; border-bottom: 1px solid #e2e8f0; font-size: 18px; font-weight: 800; color: #1e3a6b; text-align: center;"">{envia.Procesos}</td>
                    <td style=""padding: 10px; border-bottom: 1px solid #e2e8f0; font-size: 12px;"">proceso(s) a <strong>{EscapeHtml(envia.DespachoOtro)}</strong></td>
                </tr>");
        }
        foreach (var recibe in datos.ProcesosRecibe)
        {
            filasPlan.Append(@$"<tr>
                    <td style=""padding: 10px; border-bottom: 1px solid #e2e8f0; font-size: 12px; font-weight: 600; white-space: nowrap;"">📥 Recibirá</td>
                    <td style=""padding: 10px; border-bottom: 1px solid #e2e8f0; font-size: 18px; font-weight: 800; color: #1e3a6b; text-align: center;"">{recibe.Procesos}</td>
                    <td style=""padding: 10px; border-bottom: 1px solid #e2e8f0; font-size: 12px;"">proceso(s) de <strong>{EscapeHtml(recibe.DespachoOtro)}</strong></td>
                </tr>");
        }

        // Construir pasos siguientes
        var pasosBuilder = new System.Text.StringBuilder();
        if (esDespachoDescongestión)
        {
            pasosBuilder.Append(@$"<tr>
                    <td width=""34"" style=""vertical-align: top; padding: 0 0 12px 0;""><span style=""display: inline-block; width: 24px; height: 24px; line-height: 24px; text-align: center; border-radius: 50%; background-color: #1e3a6b; color: #ffffff; font-weight: 700; font-size: 12px;"">1</span></td>
                    <td style=""padding: 3px 0 12px 0;""><strong>Ingrese a RUNPD</strong> y verifique la información de la medida.</td>
                </tr>");
            pasosBuilder.Append(@$"<tr>
                    <td width=""34"" style=""vertical-align: top; padding: 0 0 12px 0;""><span style=""display: inline-block; width: 24px; height: 24px; line-height: 24px; text-align: center; border-radius: 50%; background-color: #1e3a6b; color: #ffffff; font-weight: 700; font-size: 12px;"">2</span></td>
                    <td style=""padding: 3px 0 12px 0;"">El <strong>Consejo Seccional de {EscapeHtml(datos.ConsejoSeccional)}</strong> le asignará los procesos dentro de las cantidades autorizadas.</td>
                </tr>");
            pasosBuilder.Append(@$"<tr>
                    <td width=""34"" style=""vertical-align: top; padding: 0 0 12px 0;""><span style=""display: inline-block; width: 24px; height: 24px; line-height: 24px; text-align: center; border-radius: 50%; background-color: #1e3a6b; color: #ffffff; font-weight: 700; font-size: 12px;"">3</span></td>
                    <td style=""padding: 3px 0 12px 0;"">Consulte los procesos recibidos en <em>Recepción y Seguimiento de Procesos</em> y registre sus actuaciones.</td>
                </tr>");
        }
        else
        {
            pasosBuilder.Append(@$"<tr>
                    <td width=""34"" style=""vertical-align: top; padding: 0 0 12px 0;""><span style=""display: inline-block; width: 24px; height: 24px; line-height: 24px; text-align: center; border-radius: 50%; background-color: #1e3a6b; color: #ffffff; font-weight: 700; font-size: 12px;"">1</span></td>
                    <td style=""padding: 3px 0 12px 0;""><strong>Ingrese a RUNPD</strong> y verifique la información de la medida.</td>
                </tr>");
            pasosBuilder.Append(@$"<tr>
                    <td width=""34"" style=""vertical-align: top; padding: 0 0 12px 0;""><span style=""display: inline-block; width: 24px; height: 24px; line-height: 24px; text-align: center; border-radius: 50%; background-color: #1e3a6b; color: #ffffff; font-weight: 700; font-size: 12px;"">2</span></td>
                    <td style=""padding: 3px 0 12px 0;""><strong>Registre los procesos</strong> que se trasladarán (hasta {totalEnvia} según esta medida).</td>
                </tr>");
            pasosBuilder.Append(@$"<tr>
                    <td width=""34"" style=""vertical-align: top; padding: 0 0 12px 0;""><span style=""display: inline-block; width: 24px; height: 24px; line-height: 24px; text-align: center; border-radius: 50%; background-color: #1e3a6b; color: #ffffff; font-weight: 700; font-size: 12px;"">3</span></td>
                    <td style=""padding: 3px 0 12px 0;""><strong>Envíelos al Consejo Seccional de {EscapeHtml(datos.ConsejoSeccional)}</strong> para su distribución.</td>
                </tr>");
        }

        var bannerReenvio = datos.Reenvio
            ? @$"<table border=""0"" cellpadding=""0"" cellspacing=""0"" width=""100%"" style=""margin-bottom: 20px;"">
                                    <tr><td style=""background-color: #fef3c7; border: 1px solid #fde68a; border-radius: 6px; padding: 10px 14px; font-size: 13px; color: #92400e;"">
                                        🔁 <strong>Reenvío:</strong> esta notificación reemplaza las anteriores e incluye la información actualizada de la medida.
                                    </td></tr>
                                </table>"
            : "";

        var resolucionHtml = !string.IsNullOrWhiteSpace(datos.ResolucionNumero)
            ? $"Resolución {EscapeHtml(datos.ResolucionNumero)} de {datos.ResolucionAnio} · 📎 {EscapeHtml(datos.ResolucionArchivo ?? "")}"
            : "<span style=\"color: #64748b;\">No aplica</span>";

        var descripcionHtml = !string.IsNullOrWhiteSpace(datos.Descripcion)
            ? $"<tr><td width=\"38%\" style=\"font-weight: 600; color: #64748b; vertical-align: top;\">Objeto:</td><td>{EscapeHtml(datos.Descripcion)}</td></tr>"
            : "";

        html = html.Replace("{{NOMBRE_DESPACHO}}", EscapeHtml(nombreDespacho));
        html = html.Replace("{{CODIGO_DESPACHO}}", EscapeHtml(codigoDespacho));
        html = html.Replace("{{FECHA_ENVIO}}", fechaStr);
        html = html.Replace("{{REENVIO_BANNER}}", bannerReenvio);
        html = html.Replace("{{ACUERDO}}", EscapeHtml(acuerdo));
        html = html.Replace("{{ACUERDO_ARCHIVO}}", EscapeHtml(datos.AcuerdoArchivo ?? ""));
        html = html.Replace("{{RESOLUCION}}", resolucionHtml);
        html = html.Replace("{{CONSEJO_SECCIONAL}}", EscapeHtml(datos.ConsejoSeccional));
        html = html.Replace("{{FECHA_INICIO}}", fechaInicioStr);
        html = html.Replace("{{FECHA_FIN}}", fechaFinStr);
        html = html.Replace("{{DESCRIPCION}}", descripcionHtml);
        html = html.Replace("{{FILAS_PLAN}}", filasPlan.ToString());
        var textoEnvia = totalEnvia > 0 ? $"Total a trasladar: <strong>{totalEnvia}</strong> proceso(s)." : "";
        var textoRecibe = totalRecibe > 0 ? $"Total a recibir: <strong>{totalRecibe}</strong> proceso(s)." : "";

        html = html.Replace("{{TOTAL_ENVIA_TEXTO}}", textoEnvia);
        html = html.Replace("{{TOTAL_RECIBE_TEXTO}}", textoRecibe);
        html = html.Replace("{{PASOS_SIGUIENTES}}", pasosBuilder.ToString());
        html = html.Replace("{{ENLACE_SISTEMA}}", esDespachoDescongestión ? "index_admin_d.html" : "index_admin_p.html");

        return ConstruirHtmlCorreo(
            "Registro de Medida de Descongestión - RUNPD",
            html);
    }

    /// <summary>
    /// Crea el mensaje MIME de solicitud de administrador con el HTML de la plantilla y el logo.
    /// </summary>
    private MimeMessage ConstruirMensajeSolicitudAdministrador(
        IReadOnlyList<string> correosDestino,
        DatoSolicitudAdministradorDespacho datos)
    {
        var mensaje = new MimeMessage();
        mensaje.From.Add(MailboxAddress.Parse(_configuracion.From));

        foreach (var correo in correosDestino
            .Where(correo => !string.IsNullOrWhiteSpace(correo))
            .Distinct(StringComparer.OrdinalIgnoreCase))
        {
            mensaje.To.Add(MailboxAddress.Parse(correo));
        }

        mensaje.Subject = datos.EsCambio
            ? AsuntoSolicitudCambioAdministrador
            : AsuntoSolicitudAdministrador;

        var cuerpo = new BodyBuilder
        {
            HtmlBody = ObtenerHtmlSolicitudAdministrador(datos),
        };

        var logo = cuerpo.LinkedResources.Add(
            "RUNPD.png",
            ObtenerRecurso(NombreLogo),
            ContentType.Parse("image/png"));
        logo.ContentId = IdentificadorLogo;

        mensaje.Body = cuerpo.ToMessageBody();
        return mensaje;
    }

    /// <summary>
    /// Rellena la plantilla de solicitud de administrador con los datos del despacho y el solicitante.
    /// </summary>
    private static string ObtenerHtmlSolicitudAdministrador(
        DatoSolicitudAdministradorDespacho datos)
    {
        using var lector = new StreamReader(ObtenerRecurso(NombrePlantillaSolicitudAdministrador));
        var html = lector.ReadToEnd();

        var titulo = datos.EsCambio
            ? "Solicitud de cambio de administrador"
            : "Solicitud de creación de Administrador del Despacho";

        var bloqueAdministradorActual = string.IsNullOrWhiteSpace(datos.NombreAdministradorActual)
            ? "<tr><td width=\"38%\" style=\"padding: 10px 14px; font-size: 13px; font-weight: 600; color: #64748b;\">Administrador actual:</td><td style=\"padding: 10px 14px; font-size: 13px; color: #64748b;\">Sin usuario asignado</td></tr>"
            : $@"<tr>
                    <td width=""38%"" style=""padding: 10px 14px; font-size: 13px; font-weight: 600; color: #64748b;"">Administrador actual:</td>
                    <td style=""padding: 10px 14px; font-size: 13px; color: #0f172a;"">
                        <strong>{EscapeHtml(datos.NombreAdministradorActual)}</strong>
                        ({EscapeHtml(datos.CorreoAdministradorActual ?? string.Empty)})
                        {(datos.AdministradorActualActivo == false ? "<span style=\"color: #b45309;\"> · Inactivo</span>" : "")}
                    </td>
                </tr>";

        var avisoCorreoExistente = datos.CorreoNuevoYaExiste
            ? $@"<div style=""background-color: #fef3c7; border: 1px solid #fde68a; border-radius: 6px; padding: 12px 16px; font-size: 13px; color: #92400e; margin-bottom: 20px;"">
                    <strong>Correo ya registrado:</strong> {EscapeHtml(datos.CorreoNuevoAdministrador)}
                    ya pertenece a un usuario del sistema. El Administrador del sistema debe asignarlo o actualizarlo.
                </div>"
            : string.Empty;

        html = html.Replace("{{TITULO_SOLICITUD}}", EscapeHtml(titulo));
        html = html.Replace("{{CONSEJO_SECCIONAL}}", EscapeHtml(datos.ConsejoSeccional));
        html = html.Replace("{{CODIGO_DESPACHO}}", EscapeHtml(datos.CodigoDespacho));
        html = html.Replace("{{NOMBRE_DESPACHO}}", EscapeHtml(datos.NombreDespacho));
        html = html.Replace("{{NOMBRE_SOLICITANTE}}", EscapeHtml(datos.NombreSolicitante));
        html = html.Replace("{{CORREO_SOLICITANTE}}", EscapeHtml(datos.CorreoSolicitante));
        html = html.Replace("{{BLOQUE_ADMINISTRADOR_ACTUAL}}", bloqueAdministradorActual);
        html = html.Replace("{{NOMBRE_NUEVO_ADMIN}}", EscapeHtml(datos.NombreNuevoAdministrador));
        html = html.Replace("{{CORREO_NUEVO_ADMIN}}", EscapeHtml(datos.CorreoNuevoAdministrador));
        html = html.Replace("{{AVISO_CORREO_EXISTENTE}}", avisoCorreoExistente);
        html = html.Replace(
            "{{FECHA_SOLICITUD}}",
            datos.FechaSolicitud.ToString("yyyy-MM-dd HH:mm 'UTC'"));

        return ConstruirHtmlCorreo($"{titulo} - RUNPD", html);
    }

    /// <summary>
    /// Envuelve el contenido del correo con la cabecera y el pie comunes.
    /// </summary>
    private static string ConstruirHtmlCorreo(
        string tituloDocumento,
        string contenidoHtml)
    {
        using var lector = new StreamReader(ObtenerRecurso(NombrePlantillaLayout));
        var layout = lector.ReadToEnd();

        return layout
            .Replace("{{TITULO_DOCUMENTO}}", EscapeHtml(tituloDocumento))
            .Replace("{{CONTENIDO}}", contenidoHtml);
    }

    /// <summary>
    /// Escapa un valor para su inclusión segura en HTML.
    /// </summary>
    private static string EscapeHtml(string valor)
    {
        return WebUtility.HtmlEncode(valor ?? string.Empty);
    }

    /// <summary>
    /// Obtiene una copia en memoria de un recurso embebido en el ensamblado.
    /// </summary>
    /// <exception cref="InvalidOperationException">El recurso no existe en el ensamblado.</exception>
    private static MemoryStream ObtenerRecurso(string nombreRecurso)
    {
        using var origen = Assembly.GetExecutingAssembly().GetManifestResourceStream(nombreRecurso)
            ?? throw new InvalidOperationException(
                $"No se encontró el recurso '{nombreRecurso}' en el ensamblado.");

        var copia = new MemoryStream();
        origen.CopyTo(copia);
        copia.Position = 0;
        return copia;
    }
}
