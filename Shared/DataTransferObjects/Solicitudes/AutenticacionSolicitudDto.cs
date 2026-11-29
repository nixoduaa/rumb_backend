namespace Shared.DataTransferObjects.Solicitudes
{
    /// <summary>
    /// Firma o huella. El archivo se descarga por api/solicitudes/{id}/documentos/firma/{idDocumento}. Tabla RUMB.AUTENTICACION_SOLICITUD.
    /// </summary>
    public record AutenticacionSolicitudDto
    {
        public long IdAutenticacion { get; init; }

        /// <summary>
        /// Fila de ROL_PERSONA_SOLICITUD de quien firma.
        /// </summary>
        public long? IdPersonaSolicitud { get; init; }

        /// <summary>
        /// Rol de quien firma (catálogo 343): 344 solicitante, 347 funcionario o el rol del apoyo. Sale de la fila de
        /// ROL_PERSONA_SOLICITUD de la firma (AUTENTICACION_SOLICITUD no tiene columna de rol).
        /// </summary>
        public long IdRolFirmante { get; init; }

        /// <summary>
        /// Tipo de firma (catálogo 351); 355 es huella.
        /// </summary>
        public long IdTipoAutenticacion { get; init; }

        public string? NomDocumento { get; init; }

        public long? TamanoDocumento { get; init; }

        public string? TipoContenido { get; init; }
    }
}
