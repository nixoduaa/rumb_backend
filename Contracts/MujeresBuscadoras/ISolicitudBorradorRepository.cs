using Entities.Models.MujeresBuscadoras;
using Shared.DataTransferObjects;
using Shared.DataTransferObjects.Borradores;

namespace Contracts.MujeresBuscadoras
{
    public interface ISolicitudBorradorRepository
    {
        void CreateBorrador(SolicitudBorrador borrador);

        /// <summary>
        /// Obtiene un borrador vigente del funcionario, con su documento JSON.
        /// </summary>
        Task<SolicitudBorrador?> GetBorradorAsync(long idBorrador, long idUsuario, DateTime ahora, bool trackChanges);

        /// <summary>
        /// Indica si el funcionario tiene ese borrador vigente, sin cargar su documento.
        /// </summary>
        Task<bool> ExisteBorradorAsync(long idBorrador, long idUsuario, DateTime ahora);

        /// <summary>
        /// Bandeja de borradores vigentes del funcionario, sin cargar documentos ni archivos.
        /// </summary>
        Task<PaginacionResultadoDto<BorradorBandejaDto>> GetBorradoresByFiltroAsync(BorradorFiltroDto filtro, long idUsuario, DateTime ahora);

        /// <summary>
        /// Elimina un borrador vigente del funcionario. Oracle borra sus archivos en cascada.
        /// Devuelve la cantidad de filas eliminadas.
        /// </summary>
        Task<int> DeleteBorradorAsync(long idBorrador, long idUsuario, DateTime ahora);

        /// <summary>
        /// Elimina los borradores vencidos. Devuelve la cantidad de filas eliminadas.
        /// </summary>
        Task<int> DeleteVencidosAsync(DateTime ahora);
    }
}
