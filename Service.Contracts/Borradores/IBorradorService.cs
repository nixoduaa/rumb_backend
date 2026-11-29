using Shared.DataTransferObjects;
using Shared.DataTransferObjects.Borradores;

namespace Service.Contracts.Borradores
{
    /// <summary>
    /// Borradores de solicitudes: guardan en JSON las respuestas actuales del formulario.
    /// </summary>
    public interface IBorradorService
    {
        /// <summary>
        /// Bandeja de borradores vigentes del funcionario.
        /// </summary>
        Task<RespuestaDto> GetBorradoresAsync(BorradorFiltroDto filtro);

        /// <summary>
        /// Borrador completo del funcionario.
        /// </summary>
        Task<RespuestaDto> GetBorradorAsync(long idBorrador, long idUsuario);

        /// <summary>
        /// Crea un borrador.
        /// </summary>
        Task<RespuestaDto> CreateBorradorAsync(BorradorForCreationDto borrador);

        /// <summary>
        /// Reemplaza el documento del borrador. Si el contenido no cambió, no renueva el vencimiento.
        /// </summary>
        Task<RespuestaDto> UpdateBorradorAsync(long idBorrador, BorradorForUpdateDto borrador);

        /// <summary>
        /// Elimina el borrador y todos sus archivos.
        /// </summary>
        Task<RespuestaDto> DeleteBorradorAsync(long idBorrador, long idUsuario);

        /// <summary>
        /// Agrega un archivo al borrador.
        /// </summary>
        Task<RespuestaDto> CreateArchivoAsync(long idBorrador, BorradorArchivoForCreationDto archivo);

        /// <summary>
        /// Obtiene un archivo del borrador para descargarlo.
        /// </summary>
        Task<RespuestaDto> GetArchivoAsync(long idBorrador, long idArchivo, long idUsuario);

        /// <summary>
        /// Elimina los borradores vencidos y devuelve cuántos eliminó.
        /// </summary>
        Task<int> EliminarVencidosAsync();
    }
}
