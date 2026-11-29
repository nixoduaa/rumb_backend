namespace Shared.DataTransferObjects.Borradores
{
    /// <summary>
    /// Archivo guardado en un borrador, sin su contenido.
    /// </summary>
    public record BorradorArchivoDto
    {
        public long IdArchivo { get; init; }

        public string Campo { get; init; } = string.Empty;

        public string NombreArchivo { get; init; } = string.Empty;

        public string TipoContenido { get; init; } = string.Empty;

        public int TamanoBytes { get; init; }
    }

    /// <summary>
    /// Archivo que se agrega a un borrador.
    /// </summary>
    public record BorradorArchivoForCreationDto
    {
        public long IdUsuario { get; init; }

        public string Campo { get; init; } = string.Empty;

        public string NombreArchivo { get; init; } = string.Empty;

        public byte[] Contenido { get; init; } = Array.Empty<byte>();
    }

    /// <summary>
    /// Contenido de un archivo para descargarlo.
    /// </summary>
    public record BorradorArchivoDescargaDto
    {
        public string NombreArchivo { get; init; } = string.Empty;

        public string TipoContenido { get; init; } = string.Empty;

        public byte[] Contenido { get; init; } = Array.Empty<byte>();
    }
}
