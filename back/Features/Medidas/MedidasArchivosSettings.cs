namespace Runpd.Api.Features.Medidas;

/// <summary>
/// Configuración de la carpeta donde se guardan los archivos de las medidas (MEDIDAS_ARCHIVOS_RUTA).
/// </summary>
/// <param name="Carpeta">Ruta de la carpeta de almacenamiento.</param>
public sealed record MedidasArchivosSettings(string Carpeta);
