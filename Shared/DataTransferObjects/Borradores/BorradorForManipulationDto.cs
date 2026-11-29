using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace Shared.DataTransferObjects.Borradores
{
    /// <summary>
    /// Datos comunes para crear o actualizar un borrador. El documento no exige campos completos.
    /// </summary>
    public abstract record BorradorForManipulationDto
    {
        /// <summary>
        /// Vivanto ID del funcionario que diligencia el borrador.
        /// </summary>
        [Required(ErrorMessage = "El id del usuario es un campo requerido.")]
        [Range(1, long.MaxValue, ErrorMessage = "El id del usuario debe ser mayor a 0.")]
        public long? IdUsuario { get; set; }

        /// <summary>
        /// Documento JSON con las respuestas actuales del formulario.
        /// </summary>
        [Required(ErrorMessage = "El documento del borrador es un campo requerido.")]
        public JsonElement? Documento { get; set; }

        [MaxLength(50, ErrorMessage = "El número de documento admite máximo 50 caracteres.")]
        public string? NumeroDocumento { get; set; }

        [MaxLength(400, ErrorMessage = "El nombre de la solicitante admite máximo 400 caracteres.")]
        public string? NombreSolicitante { get; set; }
    }

    /// <summary>
    /// Crea un borrador.
    /// </summary>
    public record BorradorForCreationDto : BorradorForManipulationDto;

    /// <summary>
    /// Reemplaza el documento de un borrador.
    /// </summary>
    public record BorradorForUpdateDto : BorradorForManipulationDto
    {
        /// <summary>
        /// Versión con la que se abrió el borrador. Si cambió, la API responde 409.
        /// </summary>
        [Required(ErrorMessage = "La versión del borrador es un campo requerido.")]
        [Range(1, int.MaxValue, ErrorMessage = "La versión del borrador debe ser mayor a 0.")]
        public int? VersionFila { get; set; }

        /// <summary>
        /// Archivos que siguen en uso. Los demás archivos del borrador se eliminan.
        /// </summary>
        public IEnumerable<long>? IdsArchivos { get; set; }
    }
}
