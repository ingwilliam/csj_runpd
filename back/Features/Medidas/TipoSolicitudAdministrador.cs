using System.Text.Json.Serialization;

namespace Runpd.Api.Features.Medidas;

/// <summary>
/// Indica si la solicitud crea un administrador o reemplaza al actual.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum TipoSolicitudAdministrador
{
    /// <summary>Se solicita crear o activar el administrador del despacho.</summary>
    Creacion,

    /// <summary>Se solicita cambiar el administrador actual del despacho.</summary>
    Cambio
}
