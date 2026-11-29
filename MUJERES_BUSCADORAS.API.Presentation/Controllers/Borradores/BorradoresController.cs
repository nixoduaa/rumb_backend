using COMMON.API;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Timeouts;
using Microsoft.AspNetCore.Mvc;
using Service.Contracts;
using Shared.DataTransferObjects.Borradores;

namespace MUJERES_BUSCADORAS.API.Presentation.Controllers.Borradores
{
    /// <summary>
    /// Borradores de solicitudes: guardan en JSON las respuestas actuales del formulario.
    /// </summary>
    /// <remarks>
    /// Como en Nuevo RUV, el token solo autoriza la llamada: el usuario (Vivanto ID) llega como IdUsuario.
    /// Un borrador se elimina automáticamente 7 días después de su última edición.
    /// </remarks>
    [Route("api/borradores")]
    [Authorize]
    public class BorradoresController : BaseController
    {
        /// <summary>
        /// Límite de la petición multipart: un archivo de 5 MB más el contenido del formulario.
        /// </summary>
        private const long TamanoMaximoPeticionArchivo = 6 * 1024 * 1024;

        private readonly IServiceMujeresBuscadorasManager _service;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="service"></param>
        public BorradoresController(IServiceMujeresBuscadorasManager service)
        {
            _service = service;
        }

        /// <summary>
        /// Bandeja de borradores vigentes del funcionario, del más reciente al más antiguo.
        /// </summary>
        /// <param name="filtro">Usuario, filtros y paginación.</param>
        [HttpGet]
        public async Task<IActionResult> GetBorradores([FromQuery] BorradorFiltroDto filtro)
        {
            var validacion = ValidarModelo();
            if (validacion != null)
                return validacion;

            var respuesta = await _service.BorradorService.GetBorradoresAsync(filtro);
            return ResponseDto(respuesta);
        }

        /// <summary>
        /// Borrador completo, con su documento JSON.
        /// </summary>
        /// <param name="id">Identificador del borrador.</param>
        /// <param name="usuario">Funcionario dueño del borrador.</param>
        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetBorrador(long id, [FromQuery] BorradorUsuarioDto usuario)
        {
            var validacion = ValidarModelo();
            if (validacion != null)
                return validacion;

            var respuesta = await _service.BorradorService.GetBorradorAsync(id, usuario.IdUsuario!.Value);
            return ResponseDto(respuesta);
        }

        /// <summary>
        /// Crea un borrador. El documento no exige campos completos.
        /// </summary>
        /// <param name="borrador">Usuario, documento y resumen para la bandeja.</param>
        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] BorradorForCreationDto borrador)
        {
            if (borrador is null)
                return BadRequestDto("El objeto BorradorForCreationDto no puede ser nulo.");

            var validacion = ValidarModelo();
            if (validacion != null)
                return validacion;

            var respuesta = await _service.BorradorService.CreateBorradorAsync(borrador);
            return ResponseDto(respuesta);
        }

        /// <summary>
        /// Reemplaza el documento del borrador. Si el contenido no cambió, no renueva el vencimiento.
        /// </summary>
        /// <param name="id">Identificador del borrador.</param>
        /// <param name="borrador">Usuario, versión, documento, resumen y archivos vigentes.</param>
        [HttpPut("{id:long}")]
        public async Task<IActionResult> Actualizar(long id, [FromBody] BorradorForUpdateDto borrador)
        {
            if (borrador is null)
                return BadRequestDto("El objeto BorradorForUpdateDto no puede ser nulo.");

            var validacion = ValidarModelo();
            if (validacion != null)
                return validacion;

            var respuesta = await _service.BorradorService.UpdateBorradorAsync(id, borrador);
            return ResponseDto(respuesta);
        }

        /// <summary>
        /// Elimina el borrador y todos sus archivos.
        /// </summary>
        /// <param name="id">Identificador del borrador.</param>
        /// <param name="usuario">Funcionario dueño del borrador.</param>
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Eliminar(long id, [FromQuery] BorradorUsuarioDto usuario)
        {
            var validacion = ValidarModelo();
            if (validacion != null)
                return validacion;

            var respuesta = await _service.BorradorService.DeleteBorradorAsync(id, usuario.IdUsuario!.Value);
            return ResponseDto(respuesta);
        }

        /// <summary>
        /// Agrega una firma, huella o documento soporte al borrador.
        /// </summary>
        /// <param name="id">Identificador del borrador.</param>
        /// <param name="formulario">Usuario, campo del formulario y archivo.</param>
        [HttpPost("{id:long}/archivos")]
        [RequestSizeLimit(TamanoMaximoPeticionArchivo)]
        [RequestFormLimits(MultipartBodyLengthLimit = TamanoMaximoPeticionArchivo)]
        [RequestTimeout("LargoTiempoRequest")]
        public async Task<IActionResult> CrearArchivo(long id, [FromForm] BorradorArchivoFormularioDto formulario)
        {
            var validacion = ValidarModelo();
            if (validacion != null)
                return validacion;

            await using var flujo = formulario.Archivo!.OpenReadStream();
            using var memoria = new MemoryStream((int)formulario.Archivo.Length);
            await flujo.CopyToAsync(memoria);

            var respuesta = await _service.BorradorService.CreateArchivoAsync(id, new BorradorArchivoForCreationDto
            {
                IdUsuario = formulario.IdUsuario!.Value,
                Campo = formulario.Campo!,
                NombreArchivo = formulario.Archivo.FileName,
                Contenido = memoria.ToArray()
            });
            return ResponseDto(respuesta);
        }

        /// <summary>
        /// Descarga un archivo del borrador.
        /// </summary>
        /// <param name="id">Identificador del borrador.</param>
        /// <param name="idArchivo">Identificador del archivo.</param>
        /// <param name="usuario">Funcionario dueño del borrador.</param>
        [HttpGet("{id:long}/archivos/{idArchivo:long}")]
        [RequestTimeout("LargoTiempoRequest")]
        public async Task<IActionResult> DescargarArchivo(long id, long idArchivo, [FromQuery] BorradorUsuarioDto usuario)
        {
            var validacion = ValidarModelo();
            if (validacion != null)
                return validacion;

            var respuesta = await _service.BorradorService.GetArchivoAsync(id, idArchivo, usuario.IdUsuario!.Value);
            if (respuesta.Error || respuesta.Data is not BorradorArchivoDescargaDto archivo)
                return ResponseDto(respuesta);

            Response.Headers.XContentTypeOptions = "nosniff";
            return File(archivo.Contenido, archivo.TipoContenido, archivo.NombreArchivo);
        }
    }
}
