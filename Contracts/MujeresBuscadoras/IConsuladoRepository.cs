using Entities.Models.MujeresBuscadoras;

namespace Contracts.MujeresBuscadoras
{
    public interface IConsuladoRepository
    {
        /// <summary>
        /// Consulados activos de RUMB.CONSULADO (unos 400), sin seguimiento de cambios.
        /// </summary>
        Task<IEnumerable<Consulado>> GetConsuladosActivosAsync();
    }
}
