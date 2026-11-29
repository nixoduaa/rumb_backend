using Entities.Models.MujeresBuscadoras;

namespace Contracts.MujeresBuscadoras
{
    public interface IFuncionarioRepository
    {
        /// <summary>
        /// Funcionario con ese tipo y número de documento (FUNCIONARIO_DOC_UK), activo o no.
        /// </summary>
        Task<Funcionario?> GetFuncionarioByDocAsync(long idTipoDoc, string numDoc, bool trackChanges);

        void CreateFuncionario(Funcionario funcionario);
    }
}
