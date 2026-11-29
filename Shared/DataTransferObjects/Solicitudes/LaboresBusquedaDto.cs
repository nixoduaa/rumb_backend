namespace Shared.DataTransferObjects.Solicitudes
{
    /// <summary>
    /// Labores de búsqueda de la solicitante (Sección 4 y búsqueda continua de la Sección 5). Tabla RUMB.LABORES_BUSQUEDA.
    /// </summary>
    public record LaboresBusquedaDto
    {
        public bool IndContinuaBusqueda { get; init; }

        public DateTime? FecInicioBusqueda { get; init; }

        public long? IdPaisInicio { get; init; }

        public long? IdDptoInicio { get; init; }

        public long? IdMpioInicio { get; init; }

        public bool? IndPerteneceOrganizacion { get; init; }

        public string? NomOrganizacionPertenece { get; init; }

        public bool? IndAcompanadaBusqueda { get; init; }

        public string? NomOrganizacionAcompana { get; init; }

        public IEnumerable<LaboresBusquedaRespDto> LaboresBusquedaResps { get; init; } = [];
    }
}
