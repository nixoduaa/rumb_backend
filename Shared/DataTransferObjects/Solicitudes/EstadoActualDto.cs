namespace Shared.DataTransferObjects.Solicitudes
{
    /// <summary>
    /// Respuesta del estado actual de una persona desaparecida (Sección 3). Tabla RUMB.ESTADO_ACTUAL.
    /// </summary>
    public record EstadoActualDto
    {
        public long IdPregunta { get; init; }

        public long IndRespuesta { get; init; }
    }
}
