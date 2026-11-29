using Shared.DataTransferObjects;

namespace Service.Contracts.Consulados
{
    /// <summary>
    /// Consulta del catálogo de consulados (RUMB.CONSULADO).
    /// </summary>
    public interface IConsuladoService
    {
        /// <summary>
        /// Consulados activos, ordenados por identificador.
        /// </summary>
        Task<RespuestaDto> GetConsuladosAsync();
    }
}
