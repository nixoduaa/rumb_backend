namespace Shared.DataTransferObjects.Solicitudes
{
    /// <summary>
    /// Archivo de una solicitud (soporte o firma) para descargar.
    /// </summary>
    public record DocumentoDescargaDto(string NombreArchivo, string TipoContenido, byte[] Contenido);
}
