using Contracts.MujeresBuscadoras;
using Entities.Models.MujeresBuscadoras;
using Microsoft.EntityFrameworkCore;
using Repository.Extensions;
using Shared.DataTransferObjects;
using Shared.DataTransferObjects.Borradores;
using Shared.Transversal;

namespace Repository.MujeresBuscadoras
{
    internal class SolicitudBorradorRepository(RepositoryMujeresBuscadorasContext repositoryContext)
        : RepositoryMujeresBuscadorasBase<SolicitudBorrador>(repositoryContext), ISolicitudBorradorRepository
    {
        public void CreateBorrador(SolicitudBorrador borrador) => Create(borrador);

        public async Task<SolicitudBorrador?> GetBorradorAsync(long idBorrador, long idUsuario, DateTime ahora, bool trackChanges)
        {
            return await FindByCondition(
                    b => b.IdBorrador == idBorrador && b.UsrCrea == idUsuario && b.FecVence > ahora,
                    trackChanges)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> ExisteBorradorAsync(long idBorrador, long idUsuario, DateTime ahora)
        {
            return await FindByCondition(
                    b => b.IdBorrador == idBorrador && b.UsrCrea == idUsuario && b.FecVence > ahora,
                    trackChanges: false)
                .AnyAsync();
        }

        public async Task<PaginacionResultadoDto<BorradorBandejaDto>> GetBorradoresByFiltroAsync(BorradorFiltroDto filtro, long idUsuario, DateTime ahora)
        {
            var query = FindByCondition(b => b.UsrCrea == idUsuario && b.FecVence > ahora, trackChanges: false);

            if (!string.IsNullOrWhiteSpace(filtro.Numero))
            {
                var digitos = new string(filtro.Numero.Where(char.IsDigit).ToArray());
                var idBorrador = long.TryParse(digitos, out var valor) ? valor : -1;
                query = query.Where(b => b.IdBorrador == idBorrador);
            }

            if (!string.IsNullOrWhiteSpace(filtro.Documento))
            {
                // El documento se compara solo por sus dígitos, como en la bandeja de solicitudes.
                var digitos = new string(filtro.Documento.Where(char.IsDigit).ToArray());
                if (digitos.Length > 0)
                    query = query.Where(b => b.NumDocumento != null && b.NumDocumento.Contains(digitos));
            }

            var nombre = FormatoTexto.NormalizarBusqueda(filtro.Nombre);
            if (nombre is not null)
            {
                foreach (var palabra in nombre.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                    query = query.Where(b => b.NombreBusqueda != null && b.NombreBusqueda.Contains(palabra));
            }

            return await query
                .OrderByDescending(b => b.FecVence)
                .ThenByDescending(b => b.IdBorrador)
                .Select(b => new BorradorBandejaDto
                {
                    IdBorrador = b.IdBorrador,
                    NombreSolicitante = b.NombreSolicitante,
                    NumeroDocumento = b.NumDocumento,
                    UsrCrea = b.UsrCrea,
                    FechaCreacion = b.FecCrea,
                    FechaModificacion = b.FecModifica,
                    FechaVencimiento = b.FecVence
                })
                .ToPaginadoAsync(filtro.PaginaActual, filtro.TamanoPagina);
        }

        public async Task<int> DeleteBorradorAsync(long idBorrador, long idUsuario, DateTime ahora)
        {
            return await RepositoryContext.SolicitudesBorrador
                .Where(b => b.IdBorrador == idBorrador && b.UsrCrea == idUsuario && b.FecVence > ahora)
                .ExecuteDeleteAsync();
        }

        public async Task<int> DeleteVencidosAsync(DateTime ahora)
        {
            return await RepositoryContext.SolicitudesBorrador
                .Where(b => b.FecVence <= ahora)
                .ExecuteDeleteAsync();
        }
    }
}
