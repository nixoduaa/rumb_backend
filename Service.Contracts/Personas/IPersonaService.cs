using Shared.DataTransferObjects;
using Shared.DataTransferObjects.Personas;

namespace Service.Contracts.Personas
{
    /// <summary>
    /// Consulta de personas en el maestro del RUV (RUV_TRANSVERSALES.MI_PERSONAS).
    /// </summary>
    public interface IPersonaService
    {
        /// <summary>
        /// Busca personas por tipo y número de documento. Si no hay coincidencias devuelve una lista vacía.
        /// </summary>
        Task<RespuestaDto> GetMiPersonasByDocAsync(MiPersonaFiltroDto filtro);
    }
}
