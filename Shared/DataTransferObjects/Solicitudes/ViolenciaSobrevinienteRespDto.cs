namespace Shared.DataTransferObjects.Solicitudes
{
    /// <summary>
    /// Respuesta de las violencias sobrevinientes. Tabla RUMB.VIOLENCIA_SOBREVINIENTE_RESP.
    /// </summary>
    public record ViolenciaSobrevinienteRespDto
    {
        public long IdPregunta { get; init; }

        public long IndRespuesta { get; init; }

        public string? DescRespuesta { get; init; }
    }
}
