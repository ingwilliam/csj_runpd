namespace Runpd.Api.Features.Procesos;

/// <summary>
/// Define los estados de envío de un proceso dentro del flujo de descongestión.
/// </summary>
public static class EstadosEnvioProceso
{
    /// <summary>
    /// El proceso está registrado y aún no se ha enviado al despacho destino.
    /// </summary>
    public const string Pendiente = "Pendiente";

    /// <summary>
    /// El proceso ya fue enviado al despacho destino.
    /// </summary>
    public const string Enviado = "Enviado";
}

/// <summary>
/// Define los roles que puede tener una parte dentro de un proceso.
/// </summary>
public static class RolesParteProceso
{
    /// <summary>
    /// Parte que demanda dentro del proceso.
    /// </summary>
    public const string Demandante = "Demandante";

    /// <summary>
    /// Parte que es demandada dentro del proceso.
    /// </summary>
    public const string Demandado = "Demandado";
}

/// <summary>
/// Define los tipos de persona que puede tener una parte de un proceso.
/// </summary>
public static class TiposPersonaProceso
{
    /// <summary>
    /// Persona natural, identificada por nombres y apellidos.
    /// </summary>
    public const string Natural = "Natural";

    /// <summary>
    /// Persona jurídica, identificada por su razón social.
    /// </summary>
    public const string Juridica = "Juridica";

    /// <summary>
    /// Obtiene todos los tipos de persona válidos.
    /// </summary>
    public static IReadOnlySet<string> Todos { get; } =
        new HashSet<string>(StringComparer.Ordinal) { Natural, Juridica };
}

/// <summary>
/// Define el catálogo fijo de estados procesales que puede tener un proceso.
/// </summary>
public static class EstadosProcesoDescongestion
{
    /// <summary>
    /// Proceso admitido o con mandamiento librado.
    /// </summary>
    public const string AdmitidaOLibraMandamiento = "Admitida o libra mandamiento";

    /// <summary>
    /// Proceso con la litis integrada.
    /// </summary>
    public const string IntegradaLaLitis = "Integrada la litis";

    /// <summary>
    /// Proceso pendiente de señalamiento de audiencia.
    /// </summary>
    public const string ParaSenalarFechaDeAudiencia = "Para señalar fecha de audiencia";

    /// <summary>
    /// Proceso con fecha para audiencia inicial, de instrucción y juzgamiento.
    /// </summary>
    public const string ConFechaParaAudienciaInicial = "Con fecha para audiencia inicial, de instrucción y juzgamiento";

    /// <summary>
    /// Proceso con pruebas decretadas y fecha de audiencia señalada.
    /// </summary>
    public const string DecretaPruebasYSenalaAudiencia = "Decreta pruebas y señala fecha de audiencia";

    /// <summary>
    /// Proceso en estado de fallo.
    /// </summary>
    public const string EnEstadoDeFallo = "En estado de fallo";

    /// <summary>
    /// Proceso en trámite de apelación.
    /// </summary>
    public const string ParaTramiteDeApelacion = "Para trámite de apelación";

    /// <summary>
    /// Obtiene el catálogo de estados procesales en el orden en que los presenta la interfaz.
    /// </summary>
    public static IReadOnlyList<string> Catalogo { get; } =
    [
        AdmitidaOLibraMandamiento,
        IntegradaLaLitis,
        ParaSenalarFechaDeAudiencia,
        ConFechaParaAudienciaInicial,
        DecretaPruebasYSenalaAudiencia,
        EnEstadoDeFallo,
        ParaTramiteDeApelacion
    ];

    /// <summary>
    /// Obtiene los estados procesales válidos como conjunto para las validaciones.
    /// </summary>
    public static IReadOnlySet<string> Todos { get; } =
        new HashSet<string>(Catalogo, StringComparer.Ordinal);
}
