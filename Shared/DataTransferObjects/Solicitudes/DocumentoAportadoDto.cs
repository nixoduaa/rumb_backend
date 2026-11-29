namespace Shared.DataTransferObjects.Solicitudes
{
    /// <summary>
    /// Soporte de la Sección 7. El archivo se descarga por api/solicitudes/{id}/documentos/soporte/{idDocumento}. Tabla RUMB.DOCUMENTO_APORTADO.
    /// </summary>
    public record DocumentoAportadoDto
    {
        public long IdDocumentoAportado { get; init; }

        public string? NomDocumento { get; init; }

        public long? TamanoDocumento { get; init; }

        public string? TipoContenido { get; init; }
    }
}
