namespace Shared.DataTransferObjects.Solicitudes
{
    /// <summary>
    /// Fila de la bandeja de solicitudes transmitidas.
    /// </summary>
    public record SolicitudBandejaDto
    {
        public long IdSolicitud { get; init; }

        /// <summary>
        /// NUM_FUD, sin guiones.
        /// </summary>
        public string NumeroSolicitud { get; init; } = string.Empty;

        /// <summary>
        /// El mismo número con guiones, como en la colilla.
        /// </summary>
        public string NumeroSolicitudColilla { get; init; } = string.Empty;

        /// <summary>
        /// Estado vigente de la solicitud (catálogo 308 de Transversal): el último activo de ESTADO_SOLICITUD de ese catálogo.
        /// </summary>
        public long? IdEstado { get; init; }

        /// <summary>
        /// Estado vigente de Valoración y Devoluciones (catálogo 313), paralelo al anterior: 314 Sin valorador al transmitir.
        /// </summary>
        public long? IdEstadoValoracion { get; init; }

        public DateTime FechaDeclaracion { get; init; }

        public DateTime FechaTransmision { get; init; }

        /// <summary>
        /// Id de la entidad de Transversal que atiende.
        /// </summary>
        public long IdEntidadAtiende { get; init; }

        public long? IdTipoDocumento { get; init; }

        public string? NumeroDocumento { get; init; }

        public string? PrimerNombre { get; init; }

        public string? SegundoNombre { get; init; }

        public string? PrimerApellido { get; init; }

        public string? SegundoApellido { get; init; }

        /// <summary>
        /// Nombre completo de la solicitante.
        /// </summary>
        public string NombreSolicitante => string.Join(" ",
            new[] { PrimerNombre, SegundoNombre, PrimerApellido, SegundoApellido }.Where(n => !string.IsNullOrWhiteSpace(n)));

        /// <summary>
        /// Vivanto ID del funcionario que transmitió.
        /// </summary>
        public long UsrCrea { get; init; }

        /// <summary>
        /// Nombre del funcionario de la Sección 7 D.2 (RUMB.FUNCIONARIO).
        /// </summary>
        public string? NombreFuncionario { get; init; }
    }
}
