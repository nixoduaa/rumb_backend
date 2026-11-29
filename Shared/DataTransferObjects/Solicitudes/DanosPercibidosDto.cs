namespace Shared.DataTransferObjects.Solicitudes
{
    /// <summary>
    /// Respuesta de los daños percibidos (Sección 5). Tabla RUMB.DANOS_PERCIBIDOS.
    /// </summary>
    public record DanosPercibidosDto
    {
        public long IdPregunta { get; init; }

        public long IndRespuesta { get; init; }

        public string? DescRespuesta { get; init; }
    }
}
