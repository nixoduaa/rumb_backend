namespace Shared.DataTransferObjects.Solicitudes
{
    /// <summary>
    /// Respuesta de las labores de búsqueda. Tabla RUMB.LABORES_BUSQUEDA_RESP.
    /// </summary>
    public record LaboresBusquedaRespDto
    {
        public long IdPregunta { get; init; }

        public long IndRespuesta { get; init; }

        public string? DescRespuesta { get; init; }
    }
}
