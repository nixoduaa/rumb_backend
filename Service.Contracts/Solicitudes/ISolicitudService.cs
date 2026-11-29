using Shared.DataTransferObjects;
using Shared.DataTransferObjects.Solicitudes;

namespace Service.Contracts.Solicitudes
{
    /// <summary>
    /// Consulta de solicitudes transmitidas. La captura se hace en borradores y llega a estas tablas solo al transmitir.
    /// </summary>
    public interface ISolicitudService
    {
        /// <summary>
        /// Bandeja de solicitudes transmitidas, con filtros y paginación.
        /// </summary>
        Task<RespuestaDto> GetSolicitudesAsync(SolicitudFiltroDto filtro);

        /// <summary>
        /// Solicitud transmitida completa: sus tablas, el número para la colilla y las personas en MI_PERSONAS.
        /// </summary>
        Task<RespuestaDto> GetSolicitudAsync(long idSolicitud);

        /// <summary>
        /// Archivo de una solicitud. Tipo "soporte" (DOCUMENTO_APORTADO) o "firma" (AUTENTICACION_SOLICITUD).
        /// Si encuentra el archivo, Data es un <see cref="DocumentoDescargaDto"/>.
        /// </summary>
        Task<RespuestaDto> GetDocumentoAsync(long idSolicitud, string tipo, long idDocumento);
    }
}
