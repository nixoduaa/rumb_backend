using Contracts.MujeresBuscadoras;
using Entities.Models.MujeresBuscadoras;
using Microsoft.EntityFrameworkCore;

namespace Repository.MujeresBuscadoras
{
    internal class ConsuladoRepository(RepositoryMujeresBuscadorasContext repositoryContext)
        : RepositoryMujeresBuscadorasBase<Consulado>(repositoryContext), IConsuladoRepository
    {
        public async Task<IEnumerable<Consulado>> GetConsuladosActivosAsync() =>
            await FindByCondition(c => c.IndActivo, trackChanges: false)
                .OrderBy(c => c.Id)
                .ToListAsync();
    }
}
