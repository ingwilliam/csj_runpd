namespace Runpd.Api.Features.Medidas;

/// <summary>
/// Archivo de una medida listo para descargar.
/// </summary>
/// <param name="RutaCompleta">Ruta física del archivo en la carpeta configurada.</param>
/// <param name="NombreDescarga">Nombre con el que se descarga el archivo.</param>
/// <param name="TipoContenido">Tipo MIME del archivo.</param>
public sealed record ArchivoMedida(string RutaCompleta, string NombreDescarga, string TipoContenido);
