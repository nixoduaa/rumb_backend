namespace Shared.Transversal
{
    /// <summary>
    /// Límites de los borradores de solicitudes (sección "ParametrosBorradores" de appsettings).
    /// </summary>
    public class ParametrosBorradores
    {
        public const string Seccion = "ParametrosBorradores";

        /// <summary>Días calendario que vive un borrador desde su última edición.</summary>
        public int DiasVigencia { get; set; } = 7;

        /// <summary>Minutos entre cada limpieza de borradores vencidos.</summary>
        public int MinutosLimpieza { get; set; } = 60;

        /// <summary>Tamaño máximo del documento JSON.</summary>
        public int TamanoMaximoDocumentoBytes { get; set; } = 2097152;

        /// <summary>Tamaño máximo de cada archivo.</summary>
        public int TamanoMaximoArchivoBytes { get; set; } = 5242880;

        /// <summary>Cantidad máxima de archivos de un borrador.</summary>
        public int MaximoArchivosPorBorrador { get; set; } = 50;
    }
}
