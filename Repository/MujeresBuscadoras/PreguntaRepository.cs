using Contracts.MujeresBuscadoras;
using Entities.Models.MujeresBuscadoras;
using Microsoft.EntityFrameworkCore;

namespace Repository.MujeresBuscadoras
{
    internal class PreguntaRepository(RepositoryMujeresBuscadorasContext repositoryContext)
        : RepositoryMujeresBuscadorasBase<Pregunta>(repositoryContext), IPreguntaRepository
    {
        public async Task<List<Pregunta>> GetPreguntasAsync() =>
            await FindAll(trackChanges: false).ToListAsync();
    }
}
