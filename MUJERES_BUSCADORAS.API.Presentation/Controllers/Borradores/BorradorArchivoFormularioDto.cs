using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace MUJERES_BUSCADORAS.API.Presentation.Controllers.Borradores
{
    /// <summary>
    /// Formulario multipart para agregar un archivo a un borrador.
    /// </summary>
    public class BorradorArchivoFormularioDto
    {
        /// <summary>
        /// Vivanto ID del funcionario dueño del borrador.
        /// </summary>
        [Required(ErrorMessage = "El id del usuario es un campo requerido.")]
        [Range(1, long.MaxValue, ErrorMessage = "El id del usuario debe ser mayor a 0.")]
        public long? IdUsuario { get; set; }

        /// <summary>
        /// Campo del formulario al que pertenece el archivo, por ejemplo firmaSolicitante.
        /// </summary>
        [Required(ErrorMessage = "El campo del archivo es requerido.")]
        [MaxLength(100, ErrorMessage = "El campo del archivo admite máximo 100 caracteres.")]
        public string? Campo { get; set; }

        /// <summary>
        /// Archivo que se carga.
        /// </summary>
        [Required(ErrorMessage = "El archivo es requerido.")]
        public IFormFile? Archivo { get; set; }
    }
}
