using System.Text.Json;

namespace Shared.DataTransferObjects.Borradores
{
    /// <summary>
    /// Fila de la bandeja de borradores. No incluye el JSON ni los archivos.
    /// </summary>
    public record BorradorBandejaDto
    {
        public long IdBorrador { get; init; }

        public string? NombreSolicitante { get; init; }

        public string? NumeroDocumento { get; init; }

        /// <summary>
        /// Vivanto ID del funcionario que creó el borrador.
        /// </summary>
        public long UsrCrea { get; init; }

        public DateTime FechaCreacion { get; init; }

        public DateTime? FechaModificacion { get; init; }

        public DateTime FechaVencimiento { get; init; }

        /// <summary>
        /// Días calendario que le quedan al borrador. 0 significa que vence hoy.
        /// </summary>
        public int DiasRestantes { get; init; }
    }

    /// <summary>
    /// Borrador completo, con su documento JSON.
    /// </summary>
    public record BorradorDto
    {
        public long IdBorrador { get; init; }

        /// <summary>
        /// Versión que se debe enviar en la siguiente actualización.
        /// </summary>
        public int VersionFila { get; init; }

        public JsonElement Documento { get; init; }

        /// <summary>
        /// Vivanto ID del funcionario que creó el borrador.
        /// </summary>
        public long UsrCrea { get; init; }

        public DateTime FechaCreacion { get; init; }

        public DateTime? FechaModificacion { get; init; }

        public DateTime FechaVencimiento { get; init; }

        /// <summary>
        /// Días calendario que le quedan al borrador. 0 significa que vence hoy.
        /// </summary>
        public int DiasRestantes { get; init; }
    }
}
