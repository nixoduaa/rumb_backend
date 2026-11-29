namespace Shared.DataTransferObjects.Solicitudes
{
    /// <summary>
    /// Persona de la Sección 2 con su caracterización y, si es la solicitante o una desaparecida, sus respuestas. Tabla RUMB.PERSONA_AFECTADA.
    /// </summary>
    public record PersonaAfectadaDto
    {
        public long IdPersonaAfectada { get; init; }

        public long PerId { get; init; }

        public long? IdPaisNacionalidad { get; init; }

        public CaractDifDto? CaractDif { get; init; }

        public LugarOcurrenciaDto? LugarOcurrencia { get; init; }

        public IEnumerable<EstadoActualDto> EstadoActuales { get; init; } = [];

        public LaboresBusquedaDto? LaboresBusqueda { get; init; }

        public ViolenciaSobrevinienteDto? ViolenciaSobreviniente { get; init; }

        public IEnumerable<DanosPercibidosDto> DanosPercibidos { get; init; } = [];
    }
}
