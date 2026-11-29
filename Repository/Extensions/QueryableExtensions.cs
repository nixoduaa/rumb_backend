using Microsoft.EntityFrameworkCore;
using Shared.DataTransferObjects;

namespace Repository.Extensions
{
    public static class QueryableExtensions
    {
        public static async Task<PaginacionResultadoDto<T>> ToPaginadoAsync<T>(
           this IQueryable<T> query,
           int? pagina,
           int? tamano)
        {
            var total = await query.CountAsync();

            if (pagina.HasValue && tamano.HasValue && pagina > 0 && tamano > 0)
            {
                int skip = (pagina.Value - 1) * tamano.Value;
                query = query.Skip(skip).Take(tamano.Value);
            }

            var items = await query.ToListAsync();

            return new PaginacionResultadoDto<T>
            {
                Items = items,
                TotalRegistros = total,
                PaginaActual = pagina ?? 0,
                TamanoPagina = tamano ?? 0
            };
        }
    }
}
