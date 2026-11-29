namespace Shared.DataTransferObjects.Consulados
{
    /// <summary>
    /// Consulado de RUMB.CONSULADO, con la misma forma que una entidad de Transversal (api/entidades).
    /// </summary>
    public record ConsuladoDto
    {
        public long Id { get; init; }

        public string Nombre { get; init; } = null!;

        public string? Abrev { get; init; }

        public long IdTipoEntidad { get; init; }

        /// <summary>
        /// IdCiudad del catálogo de ciudades de Transversal.
        /// </summary>
        public long IdCiudad { get; init; }

        public long? IdSectorEstatal { get; init; }
    }
}
