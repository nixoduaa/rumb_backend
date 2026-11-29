using Contracts.MujeresBuscadoras;
using Entities.Models.MujeresBuscadoras;
using Microsoft.EntityFrameworkCore;

namespace Repository.MujeresBuscadoras
{
    internal class FuncionarioRepository(RepositoryMujeresBuscadorasContext repositoryContext)
        : RepositoryMujeresBuscadorasBase<Funcionario>(repositoryContext), IFuncionarioRepository
    {
        public async Task<Funcionario?> GetFuncionarioByDocAsync(long idTipoDoc, string numDoc, bool trackChanges) =>
            await FindByCondition(f => f.IdTipoDoc == idTipoDoc && f.NumDoc == numDoc, trackChanges)
                .FirstOrDefaultAsync();

        public void CreateFuncionario(Funcionario funcionario) => Create(funcionario);
    }
}
