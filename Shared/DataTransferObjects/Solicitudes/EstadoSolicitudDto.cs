namespace Shared.DataTransferObjects.Solicitudes
{
    /// <summary>
    /// Estado de la solicitud. Tabla RUMB.ESTADO_SOLICITUD, que guarda dos estados paralelos: el de la solicitud
    /// (catálogo 308 de Transversal) y el de Valoración y Devoluciones (catálogo 313).
    /// </summary>
    public record EstadoSolicitudDto
    {
        /// <summary>
        /// Orden de registro: desempata dos estados con la misma fecha.
        /// </summary>
        public long IdEstadoSolicitud { get; init; }

        public long IdEstado { get; init; }

        public DateTime FecEstado { get; init; }
    }
}
