using COMMON.API;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Contracts;

namespace MUJERES_BUSCADORAS.API.Presentation.Controllers.Devoluciones
{
    /// <summary>
    /// Módulo Devoluciones: revisión, por el analista, de las solicitudes devueltas por el valorador.
    /// Las acciones cuelgan de api/solicitudes porque así las consume el frontend.
    /// </summary>
    /// <remarks>
    /// Endpoints pendientes según el contrato del frontend (utils/rumbApi.ts):
    /// POST api/solicitudes/{id}/retornar-ministerio-publico   { observaciones }
    /// POST api/solicitudes/{id}/retornar-valorador            { observaciones } (al menos una)
    /// </remarks>
    [Route("api/solicitudes")]
    [Authorize]
    public class DevolucionesController : BaseController
    {
        private readonly IServiceMujeresBuscadorasManager _service;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="service"></param>
        public DevolucionesController(IServiceMujeresBuscadorasManager service)
        {
            _service = service;
        }
    }
}
