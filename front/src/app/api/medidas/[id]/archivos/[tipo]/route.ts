import { BackendError, getMedidaArchivoInBackend } from "@/lib/backend/client";
import { getSession } from "@/lib/auth/session-claims";

type ContextoRuta = { params: Promise<{ id: string; tipo: string }> };

const TIPOS_VALIDOS = new Set(["acuerdo", "resolucion"]);

/**
 * Descarga un archivo de una medida. El navegador no puede llamar al backend directamente porque el token
 * vive en una cookie httpOnly, así que esta ruta lo lee y reenvía el archivo.
 * @param _peticion Petición del navegador; no se usa.
 * @param contexto Parámetros dinámicos de la ruta: identificador de la medida y tipo de archivo.
 * @returns El archivo o una respuesta de error.
 */
export async function GET(_peticion: Request, contexto: ContextoRuta) {
  const { id, tipo } = await contexto.params;
  if (!TIPOS_VALIDOS.has(tipo)) {
    return Response.json({ mensaje: "Tipo de archivo no válido." }, { status: 400 });
  }

  const session = await getSession();
  if (!session) {
    return Response.json({ mensaje: "La sesión expiró." }, { status: 401 });
  }

  try {
    const respuesta = await getMedidaArchivoInBackend(
      session.token,
      id,
      tipo as "acuerdo" | "resolucion",
    );

    const tipoContenido = respuesta.headers.get("content-type") ?? "application/octet-stream";
    const nombreDescarga = respuesta.headers.get("content-disposition");

    return new Response(respuesta.body, {
      status: 200,
      headers: {
        "Content-Type": tipoContenido,
        ...(nombreDescarga ? { "Content-Disposition": nombreDescarga } : {}),
        "Cache-Control": "private, no-store",
      },
    });
  } catch (error) {
    if (error instanceof BackendError && error.status === 401) {
      return Response.json({ mensaje: "La sesión expiró." }, { status: 401 });
    }

    if (error instanceof BackendError && error.status === 404) {
      return Response.json({ mensaje: "No se encontró el archivo solicitado." }, { status: 404 });
    }

    console.error("Error al descargar el archivo de la medida:", error);
    return Response.json(
      { mensaje: "No se pudo descargar el archivo. Intenta más tarde." },
      { status: 502 },
    );
  }
}
