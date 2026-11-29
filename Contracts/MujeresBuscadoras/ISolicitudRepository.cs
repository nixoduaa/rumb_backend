using Entities.Models.MujeresBuscadoras;
using Shared.DataTransferObjects;
using Shared.DataTransferObjects.Solicitudes;
using Shared.Transversal;

namespace Contracts.MujeresBuscadoras
{
    public interface ISolicitudRepository
    {
        /// <summary>
        /// Agrega la solicitud con todo su grafo (personas, respuestas, archivos y estado).
        /// </summary>
        void CreateSolicitud(Solicitud solicitud);

        /// <summary>
        /// Indica si ya existe una solicitud con ese NUM_FUD.
        /// </summary>
        Task<bool> ExisteNumeroAsync(string numFud);

        /// <summary>
        /// Solicitud activa con todas sus tablas (solo filas activas), o null si no existe. Las firmas vienen dentro de
        /// ROL_PERSONA_SOLICITUD; los datos de contacto no se incluyen (no tienen ID_SOLICITUD).
        /// </summary>
        Task<Solicitud?> GetSolicitudAsync(long idSolicitud, bool trackChanges);

        Task<PaginacionResultadoDto<SolicitudBandejaDto>> GetSolicitudesByFiltroAsync(SolicitudFiltroDto filtro, ParametrosRumb parametros);

        Task<DocumentoAportado?> GetDocumentoAportadoAsync(long idSolicitud, long idDocumento);

        Task<AutenticacionSolicitud?> GetAutenticacionAsync(long idSolicitud, long idAutenticacion);
    }
}
