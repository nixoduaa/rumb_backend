using System.ComponentModel.DataAnnotations;

namespace Shared.DataTransferObjects.Personas
{
    /// <summary>
    /// Persona encontrada en RUV_TRANSVERSALES.MI_PERSONAS.
    /// </summary>
    public record MiPersonaDto
    {
        /// <summary>
        /// PER_ID de MI_PERSONAS.
        /// </summary>
        public long PerId { get; init; }

        public long? IdTipoDocumento { get; init; }

        public string? NumeroDocumento { get; init; }

        public string? PrimerNombre { get; init; }

        public string? SegundoNombre { get; init; }

        public string? PrimerApellido { get; init; }

        public string? SegundoApellido { get; init; }

        public DateTime? FechaNacimiento { get; init; }
    }

    /// <summary>
    /// Búsqueda en MI_PERSONAS por documento.
    /// </summary>
    public record MiPersonaFiltroDto
    {
        /// <summary>
        /// Tipo de documento: catálogo de Transversal, padre 1.
        /// </summary>
        [Required(ErrorMessage = "El tipo de documento es un campo requerido.")]
        [Range(1, long.MaxValue, ErrorMessage = "El tipo de documento debe ser mayor a 0.")]
        public long? IdTipoDocumento { get; set; }

        [Required(ErrorMessage = "El número de documento es un campo requerido.")]
        [MaxLength(50, ErrorMessage = "El número de documento admite máximo 50 caracteres.")]
        public string? NumeroDocumento { get; set; }
    }
}
