using Contracts.MujeresBuscadoras;
using Entities.Models.MujeresBuscadoras;
using Microsoft.EntityFrameworkCore;

namespace Repository.MujeresBuscadoras
{
    internal class SolicitudBorradorArchivoRepository(RepositoryMujeresBuscadorasContext repositoryContext)
        : RepositoryMujeresBuscadorasBase<SolicitudBorradorArchivo>(repositoryContext), ISolicitudBorradorArchivoRepository
    {
        public void CreateArchivo(SolicitudBorradorArchivo archivo) => Create(archivo);

        public async Task<SolicitudBorradorArchivo?> GetArchivoAsync(long idBorrador, long idArchivo)
        {
            return await FindByCondition(a => a.IdBorrador == idBorrador && a.IdArchivo == idArchivo, trackChanges: false)
                .FirstOrDefaultAsync();
        }

        public async Task<List<long>> GetIdsByBorradorAsync(long idBorrador)
        {
            return await FindByCondition(a => a.IdBorrador == idBorrador, trackChanges: false)
                .Select(a => a.IdArchivo)
                .ToListAsync();
        }

        public async Task DeleteArchivosAsync(long idBorrador, IEnumerable<long> idsArchivos)
        {
            foreach (var idArchivo in idsArchivos)
            {
                await RepositoryContext.SolicitudBorradorArchivos
                    .Where(a => a.IdBorrador == idBorrador && a.IdArchivo == idArchivo)
                    .ExecuteDeleteAsync();
            }
        }
    }
}
