using System.ComponentModel.DataAnnotations;

namespace Shared.DataTransferObjects.Borradores
{
    /// <summary>
    /// Filtros de la bandeja de borradores. La paginación y el usuario son obligatorios.
    /// </summary>
    public record BorradorFiltroDto : PaginacionBaseDto
    {
        /// <summary>
        /// Vivanto ID del funcionario dueño de los borradores.
        /// </summary>
        [Required(ErrorMessage = "El id del usuario es un campo requerido.")]
        [Range(1, long.MaxValue, ErrorMessage = "El id del usuario debe ser mayor a 0.")]
        public long? IdUsuario { get; set; }

        /// <summary>
        /// Id del borrador.
        /// </summary>
        public string? Numero { get; set; }

        /// <summary>
        /// Nombre o apellidos de la solicitante. Cada palabra debe aparecer en el nombre completo.
        /// </summary>
        public string? Nombre { get; set; }

        /// <summary>
        /// Documento de la solicitante. Se comparan solo los dígitos.
        /// </summary>
        public string? Documento { get; set; }
    }

    /// <summary>
    /// Funcionario que consulta o elimina un borrador.
    /// </summary>
    public record BorradorUsuarioDto
    {
        /// <summary>
        /// Vivanto ID del funcionario dueño del borrador.
        /// </summary>
        [Required(ErrorMessage = "El id del usuario es un campo requerido.")]
        [Range(1, long.MaxValue, ErrorMessage = "El id del usuario debe ser mayor a 0.")]
        public long? IdUsuario { get; set; }
    }
}
