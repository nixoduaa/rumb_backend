using COMMON.API;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Contracts;

namespace MUJERES_BUSCADORAS.API.Presentation.Controllers.Consulados
{
    /// <summary>
    /// Catálogo de consulados del Lugar de la Solicitud (RUMB.CONSULADO).
    /// </summary>
    [Route("api/consulados")]
    [Authorize]
    public class ConsuladosController : BaseController
    {
        private readonly IServiceMujeresBuscadorasManager _service;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="service"></param>
        public ConsuladosController(IServiceMujeresBuscadorasManager service)
        {
            _service = service;
        }

        /// <summary>
        /// Lista los consulados activos, con la misma forma que las entidades de Transversal.
        /// IdCiudad es la ciudad del catálogo de Transversal donde está cada uno.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetConsulados()
        {
            var respuesta = await _service.ConsuladoService.GetConsuladosAsync();
            return ResponseDto(respuesta);
        }
    }
}
