namespace Runpd.Api.Features.Medidas;

/// <summary>
/// Valida y guarda en disco los archivos de las medidas (acuerdos y resoluciones).
/// Solo guarda el nombre generado; la ruta base viene de la configuración MEDIDAS_ARCHIVOS_RUTA.
/// </summary>
public sealed class AlmacenArchivosMedida
{
    /// <summary>Tamaño máximo permitido por archivo: 15 MB.</summary>
    public const long TamanoMaximoBytes = 15 * 1024 * 1024;

    // Extensiones permitidas: PDF, Word y Excel.
    private static readonly HashSet<string> ExtensionesPermitidas = new(StringComparer.OrdinalIgnoreCase)
    {
        ".pdf", ".doc", ".docx", ".xls", ".xlsx"
    };

    private readonly string _carpeta;

    /// <summary>
    /// Inicializa el almacén con la carpeta configurada.
    /// La ruta se resuelve a absoluta porque ASP.NET no sirve archivos con rutas relativas.
    /// </summary>
    /// <param name="configuracion">Carpeta de almacenamiento de los archivos.</param>
    public AlmacenArchivosMedida(MedidasArchivosSettings configuracion)
    {
        _carpeta = Path.GetFullPath(configuracion.Carpeta);
    }

    /// <summary>
    /// Indica si el archivo tiene una extensión permitida, tamaño mayor que cero y no supera 15 MB.
    /// </summary>
    /// <param name="archivo">Archivo recibido en la solicitud.</param>
    /// <returns><see langword="true"/> si el archivo puede guardarse.</returns>
    public static bool EsArchivoValido(IFormFile archivo)
    {
        var extension = Path.GetExtension(archivo.FileName);

        return ExtensionesPermitidas.Contains(extension)
            && archivo.Length > 0
            && archivo.Length <= TamanoMaximoBytes;
    }

    /// <summary>
    /// Guarda el archivo con un nombre único y devuelve solo ese nombre.
    /// Si la escritura falla, elimina el archivo parcial antes de propagar el error.
    /// </summary>
    /// <param name="archivo">Archivo ya validado con <see cref="EsArchivoValido"/>.</param>
    /// <param name="tokenCancelacion">Token para cancelar la operación.</param>
    /// <returns>El nombre con el que quedó guardado el archivo.</returns>
    /// <exception cref="IOException">Si no se puede escribir el archivo en la carpeta configurada.</exception>
    public async Task<string> GuardarAsync(IFormFile archivo, CancellationToken tokenCancelacion)
    {
        var extension = Path.GetExtension(archivo.FileName).ToLowerInvariant();
        var nombre = $"{Guid.NewGuid()}{extension}";
        var ruta = Path.Combine(_carpeta, nombre);

        Directory.CreateDirectory(_carpeta);

        try
        {
            await using var flujo = File.Create(ruta);
            await archivo.CopyToAsync(flujo, tokenCancelacion);
        }
        catch
        {
            // Evita dejar archivos incompletos en disco; el error se vuelve a lanzar.
            File.Delete(ruta);
            throw;
        }

        return nombre;
    }

    /// <summary>
    /// Devuelve la ruta física de un archivo guardado, saneando el nombre para no salir de la carpeta.
    /// </summary>
    /// <param name="nombre">Nombre del archivo guardado.</param>
    /// <returns>Ruta física dentro de la carpeta configurada.</returns>
    public string ObtenerRutaCompleta(string nombre)
    {
        return Path.Combine(_carpeta, Path.GetFileName(nombre));
    }

    /// <summary>
    /// Indica si el archivo guardado existe en la carpeta configurada.
    /// </summary>
    /// <param name="nombre">Nombre del archivo guardado.</param>
    /// <returns><see langword="true"/> si el archivo existe.</returns>
    public bool Existe(string nombre)
    {
        return File.Exists(ObtenerRutaCompleta(nombre));
    }

    /// <summary>
    /// Obtiene el tipo MIME de un archivo a partir de su extensión.
    /// </summary>
    /// <param name="nombre">Nombre del archivo.</param>
    /// <returns>Tipo MIME del archivo o <c>application/octet-stream</c> si la extensión no está soportada.</returns>
    public static string ObtenerTipoContenido(string nombre)
    {
        return Path.GetExtension(nombre).ToLowerInvariant() switch
        {
            ".pdf" => "application/pdf",
            ".doc" => "application/msword",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            ".xls" => "application/vnd.ms-excel",
            ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            _ => "application/octet-stream"
        };
    }

    /// <summary>
    /// Elimina los archivos indicados de la carpeta configurada. Se usa para deshacer un guardado fallido.
    /// </summary>
    /// <param name="nombres">Nombres de los archivos a eliminar.</param>
    public void Eliminar(IEnumerable<string> nombres)
    {
        foreach (var nombre in nombres)
        {
            File.Delete(Path.Combine(_carpeta, nombre));
        }
    }
}
