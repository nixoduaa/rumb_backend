using COMMON.API;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Timeouts;
using Microsoft.AspNetCore.Mvc;
using Service.Contracts;
using Shared.DataTransferObjects.Solicitudes;
using Shared.DataTransferObjects.Solicitudes.Transmision;
using System.Text.Json;

namespace MUJERES_BUSCADORAS.API.Presentation.Controllers.Solicitudes
{
    /// <summary>
    /// Módulo Solicitudes: transmisión de la solicitud completa y consulta de las transmitidas.
    /// </summary>
    /// <remarks>
    /// La captura se guarda en borradores (api/borradores); una solicitud llega a las tablas de RUMB solo al transmitir.
    /// Como en Nuevo RUV, el token solo autoriza la llamada: el usuario (Vivanto ID) llega en los datos como IdUsuario.
    /// </remarks>
    [Route("api/solicitudes")]
    [Authorize]
    public class SolicitudesController : BaseController
    {
        /// <summary>
        /// Tope de la petición de transmisión: datos y archivos (60 archivos de hasta 5 MB caben con holgura en formularios reales).
        /// </summary>
        private const long TamanoMaximoTransmision = 100L * 1024 * 1024;

        private static readonly JsonSerializerOptions OpcionesDatos = new() { PropertyNameCaseInsensitive = true };

        private readonly IServiceMujeresBuscadorasManager _service;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="service"></param>
        public SolicitudesController(IServiceMujeresBuscadorasManager service)
        {
            _service = service;
        }

        /// <summary>
        /// Bandeja de solicitudes transmitidas: filtros por número, nombre y documento de la solicitante y por estado,
        /// con paginación. Ordenada de la más reciente a la más antigua.
        /// </summary>
        /// <param name="filtro">Filtros y paginación.</param>
        [HttpGet]
        public async Task<IActionResult> GetSolicitudes([FromQuery] SolicitudFiltroDto filtro)
        {
            var validacion = ValidarModelo();
            if (validacion != null)
                return validacion;

            var respuesta = await _service.SolicitudService.GetSolicitudesAsync(filtro);
            return ResponseDto(respuesta);
        }

        /// <summary>
        /// Solicitud transmitida completa, para consultarla y generar su colilla: sus tablas, el número con y sin
        /// guiones y la identificación de sus personas en MI_PERSONAS. Los archivos se descargan aparte.
        /// </summary>
        /// <param name="id">Identificador de la solicitud.</param>
        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetSolicitud(long id)
        {
            var respuesta = await _service.SolicitudService.GetSolicitudAsync(id);
            return ResponseDto(respuesta);
        }

        /// <summary>
        /// Transmite la solicitud completa (multipart/form-data).
        /// </summary>
        /// <remarks>
        /// - Campo "Datos": JSON con <see cref="TransmisionSolicitudDto"/>.
        /// - Un campo por archivo: el nombre del campo es la clave que citan Firmas[].ClaveArchivo y Soportes[].ClaveArchivo.
        ///
        /// Responde el número de la solicitud para la colilla. 422 con la lista de errores si algo no es válido;
        /// 409 si la solicitud ya fue transmitida.
        /// </remarks>
        [HttpPost("transmitir")]
        [RequestSizeLimit(TamanoMaximoTransmision)]
        [RequestFormLimits(MultipartBodyLengthLimit = TamanoMaximoTransmision)]
        [RequestTimeout("LargoTiempoRequest")]
        public async Task<IActionResult> Transmitir()
        {
            if (!Request.HasFormContentType)
                return BadRequestDto("La transmisión debe enviarse como multipart/form-data.");

            var formulario = await Request.ReadFormAsync();
            var json = formulario["Datos"].ToString();
            if (string.IsNullOrWhiteSpace(json))
                return BadRequestDto("Falta el campo Datos con el JSON de la solicitud.");

            TransmisionSolicitudDto? datos;
            try
            {
                datos = JsonSerializer.Deserialize<TransmisionSolicitudDto>(json, OpcionesDatos);
            }
            catch (JsonException ex)
            {
                return BadRequestDto($"El campo Datos no es un JSON válido: {ex.Message}");
            }

            if (datos is null)
                return BadRequestDto("El campo Datos no puede ser nulo.");

            var archivos = new List<ArchivoTransmisionDto>();
            foreach (var archivo in formulario.Files)
            {
                using var memoria = new MemoryStream();
                await archivo.CopyToAsync(memoria);
                archivos.Add(new ArchivoTransmisionDto(archivo.Name, archivo.FileName, memoria.ToArray()));
            }

            var respuesta = await _service.TransmisionService.TransmitirAsync(datos, archivos);
            return ResponseDto(respuesta);
        }

        /// <summary>
        /// Descarga un archivo de una solicitud transmitida.
        /// </summary>
        /// <param name="id">Identificador de la solicitud.</param>
        /// <param name="tipo">"soporte" (documentos aportados) o "firma" (firmas y huellas).</param>
        /// <param name="idDocumento">ID_DOCUMENTO_APORTADO o ID_AUTENTICACION.</param>
        [HttpGet("{id:long}/documentos/{tipo}/{idDocumento:long}")]
        [RequestTimeout("LargoTiempoRequest")]
        public async Task<IActionResult> DescargarDocumento(long id, string tipo, long idDocumento)
        {
            var respuesta = await _service.SolicitudService.GetDocumentoAsync(id, tipo, idDocumento);
            if (respuesta.Error || respuesta.Data is not DocumentoDescargaDto documento)
                return ResponseDto(respuesta);

            Response.Headers.XContentTypeOptions = "nosniff";
            return File(documento.Contenido, documento.TipoContenido, documento.NombreArchivo);
        }
    }
}
