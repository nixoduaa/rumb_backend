namespace Shared.Transversal
{
    /// <summary>
    /// Tipos de archivo que admite el formulario (borradores y transmisión).
    /// El tipo se toma de la extensión y no del dato que envía el navegador.
    /// </summary>
    public static class TiposArchivo
    {
        public static readonly IReadOnlyDictionary<string, string> Permitidos =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                [".png"] = "image/png",
                [".jpg"] = "image/jpeg",
                [".jpeg"] = "image/jpeg",
                [".gif"] = "image/gif",
                [".bmp"] = "image/bmp",
                [".webp"] = "image/webp",
                [".tif"] = "image/tiff",
                [".tiff"] = "image/tiff",
                [".pdf"] = "application/pdf",
                [".doc"] = "application/msword",
                [".docx"] = "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                [".xls"] = "application/vnd.ms-excel",
                [".xlsx"] = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
            };

        /// <summary>Tipo MIME según la extensión del nombre, o null si no se admite.</summary>
        public static string? Obtener(string nombreArchivo) =>
            Permitidos.TryGetValue(Path.GetExtension(nombreArchivo), out var tipo) ? tipo : null;
    }
}
