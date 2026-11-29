namespace Shared.DataTransferObjects.Solicitudes
{
    /// <summary>
    /// Violencias sobrevinientes de la solicitante (Sección 5). Tabla RUMB.VIOLENCIA_SOBREVINIENTE.
    /// </summary>
    public record ViolenciaSobrevinienteDto
    {
        public string? NomEntidadAcudio { get; init; }

        public IEnumerable<ViolenciaSobrevinienteRespDto> ViolenciaSobrevinienteResps { get; init; } = [];
    }
}
