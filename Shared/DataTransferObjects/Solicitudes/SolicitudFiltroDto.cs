using System.ComponentModel.DataAnnotations;

namespace Shared.DataTransferObjects.Solicitudes
{
    /// <summary>
    /// Filtros de la bandeja de solicitudes. Todos son opcionales; la paginación es obligatoria.
    /// </summary>
    public record SolicitudFiltroDto : PaginacionBaseDto
    {
        /// <summary>
        /// Número de la solicitud (NUM_FUD) o parte de él, con o sin guiones: "1002366063-20-1432" o "1002366063".
        /// </summary>
        public string? Numero { get; set; }

        /// <summary>
        /// Nombre o apellidos de la solicitante. Cada palabra debe aparecer en el nombre completo, con o sin tildes.
        /// </summary>
        public string? Nombre { get; set; }

        /// <summary>
        /// Documento de la solicitante. Se comparan solo los dígitos.
        /// </summary>
        public string? Documento { get; set; }

        /// <summary>
        /// Estado vigente de la solicitud (catálogo 308 de Transversal): 310 Trasmitida, 311 Devuelta.
        /// </summary>
        [Range(1, long.MaxValue, ErrorMessage = "El estado debe ser mayor a 0.")]
        public long? IdEstado { get; set; }

        /// <summary>
        /// Estado vigente de Valoración y Devoluciones (catálogo 313): 314 Sin valorador, 315 Pendiente por Valorar, etc.
        /// </summary>
        [Range(1, long.MaxValue, ErrorMessage = "El estado de valoración debe ser mayor a 0.")]
        public long? IdEstadoValoracion { get; set; }

        /// <summary>
        /// true: solo las solicitudes que tienen estado de Valoración y Devoluciones (bandeja de Valoración).
        /// </summary>
        public bool? EnValoracion { get; set; }
    }
}
