using COMMON.API;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Contracts;

namespace MUJERES_BUSCADORAS.API.Presentation.Controllers.Valoracion
{
    /// <summary>
    /// Módulo Valoración: asignación de valorador, acto administrativo y devolución.
    /// Las acciones cuelgan de api/solicitudes porque así las consume el frontend.
    /// </summary>
    /// <remarks>
    /// Endpoints pendientes según el contrato del frontend (utils/rumbApi.ts):
    /// POST api/solicitudes/{id}/asignar-valorador      { valoradorId }
    /// POST api/solicitudes/{id}/acto-administrativo    Estado final
    /// POST api/solicitudes/{id}/devolucion             { causales: [{ codigo, observacion }] }
    /// GET  api/valoradores                             Búsqueda por nombre o cédula (busqueda, pagina)
    /// </remarks>
    [Route("api/solicitudes")]
    [Authorize]
    public class ValoracionController : BaseController
    {
        private readonly IServiceMujeresBuscadorasManager _service;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="service"></param>
        public ValoracionController(IServiceMujeresBuscadorasManager service)
        {
            _service = service;
        }
    }
}
