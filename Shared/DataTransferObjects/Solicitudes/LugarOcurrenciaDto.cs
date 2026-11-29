namespace Shared.DataTransferObjects.Solicitudes
{
    /// <summary>
    /// Lugar de la desaparición (Sección 3). Tabla RUMB.LUGAR_OCURRENCIA.
    /// </summary>
    public record LugarOcurrenciaDto
    {
        public long? IdTipoTerritorio { get; init; }

        public long? IdPaisDesaparece { get; init; }

        public long? IdDptoDesaparece { get; init; }

        public long? IdMpioCiudadDesaparece { get; init; }
    }
}
