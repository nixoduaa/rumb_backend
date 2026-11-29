using System.ComponentModel.DataAnnotations;

namespace Shared.DataTransferObjects
{
    public abstract record PaginacionBaseDto
    {
        [Required(ErrorMessage = "El número de página actual es un campo requerido.")]
        [SwaggerOrder(100)]
        public int? PaginaActual { get; set; }

        [Required(ErrorMessage = "El tamaño de los registros por página es un campo requerido.")]
        [SwaggerOrder(101)]
        public int? TamanoPagina { get; set; }

        [SwaggerOrder(102)]
        public string? Order { get; set; }

        [SwaggerOrder(103)]
        public string? TextoBusqueda { get; set; }
    }
}
