using Entities.Models.MujeresBuscadoras;

namespace Contracts.MujeresBuscadoras
{
    public interface ISolicitudBorradorArchivoRepository
    {
        void CreateArchivo(SolicitudBorradorArchivo archivo);

        /// <summary>
        /// Obtiene un archivo del borrador, con su contenido.
        /// </summary>
        Task<SolicitudBorradorArchivo?> GetArchivoAsync(long idBorrador, long idArchivo);

        /// <summary>
        /// Ids de los archivos del borrador, sin cargar su contenido.
        /// </summary>
        Task<List<long>> GetIdsByBorradorAsync(long idBorrador);

        /// <summary>
        /// Elimina los archivos indicados del borrador.
        /// </summary>
        Task DeleteArchivosAsync(long idBorrador, IEnumerable<long> idsArchivos);
    }
}
