using COMMON.API;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.Contracts;
using Shared.DataTransferObjects.Personas;

namespace MUJERES_BUSCADORAS.API.Presentation.Controllers.Personas
{
    /// <summary>
    /// Consulta de personas en el maestro del RUV (RUV_TRANSVERSALES.MI_PERSONAS).
    /// </summary>
    [Route("api/personas")]
    [Authorize]
    public class PersonasController : BaseController
    {
        private readonly IServiceMujeresBuscadorasManager _service;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="service"></param>
        public PersonasController(IServiceMujeresBuscadorasManager service)
        {
            _service = service;
        }

        /// <summary>
        /// Busca una persona en MI_PERSONAS por tipo y número de documento.
        /// Devuelve una lista vacía si no la encuentra.
        /// </summary>
        /// <param name="filtro">Tipo (catálogo de Transversal, padre 1) y número de documento.</param>
        [HttpGet("mi-personas")]
        public async Task<IActionResult> GetMiPersonas([FromQuery] MiPersonaFiltroDto filtro)
        {
            var validacion = ValidarModelo();
            if (validacion != null)
                return validacion;

            var respuesta = await _service.PersonaService.GetMiPersonasByDocAsync(filtro);
            return ResponseDto(respuesta);
        }
    }
}
