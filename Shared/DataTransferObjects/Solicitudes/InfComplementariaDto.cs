namespace Shared.DataTransferObjects.Solicitudes
{
    /// <summary>
    /// Información complementaria (Sección 6). Tabla RUMB.INF_COMPLEMENTARIA.
    /// </summary>
    public record InfComplementariaDto
    {
        public string? DescComplementaria { get; init; }
    }
}
