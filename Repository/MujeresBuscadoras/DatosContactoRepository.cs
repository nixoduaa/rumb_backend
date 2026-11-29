using Contracts.MujeresBuscadoras;
using Entities.Models.MujeresBuscadoras;
using Microsoft.EntityFrameworkCore;

namespace Repository.MujeresBuscadoras
{
    internal class DatosContactoRepository(RepositoryMujeresBuscadorasContext repositoryContext)
        : RepositoryMujeresBuscadorasBase<DatosContacto>(repositoryContext), IDatosContactoRepository
    {
        public void CreateDatosContacto(DatosContacto contacto) => Create(contacto);

        public async Task<IEnumerable<DatosContacto>> GetContactosVigentesAsync(IReadOnlyCollection<long> perIds, bool trackChanges)
        {
            if (perIds.Count == 0)
                return [];

            var filas = await FindByCondition(c => perIds.Contains(c.PerId) && c.IndActivo, trackChanges)
                .OrderByDescending(c => c.IdContacto)
                .ToListAsync();

            // La tabla no tiene UNIQUE en PER_ID + ID_TIPO_CONTACTO: si dos transmisiones simultáneas dejaron dos filas, vale la última.
            return filas.GroupBy(c => (c.PerId, c.IdTipoContacto)).Select(g => g.First()).ToList();
        }
    }
}
