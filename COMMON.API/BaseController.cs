using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shared.DataTransferObjects;

namespace COMMON.API
{
    [ApiController]
    public abstract class BaseController : ControllerBase
    {
        protected IActionResult? ValidarModelo()
        {
            if (!ModelState.IsValid)
            {
                var errores = ModelState
                    .Where(ms => ms.Value?.Errors.Count > 0)
                    .ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value?.Errors.Select(e => e.ErrorMessage).ToArray()
                    );

                var respuesta = new RespuestaDto
                {
                    StatusCode = 422,
                    Error = true,
                    Message = "La solicitud contiene errores de validación.",
                    Data = errores
                };

                return UnprocessableEntity(respuesta);
            }

            return null;
        }

        /// <summary>
        /// Devuelve 200 cuando la respuesta no tiene error. Si tiene error, responde con el StatusCode
        /// del RespuestaDto (404, 409, 422...) o 400 si no trae un código de error válido.
        /// </summary>
        protected IActionResult ResponseDto(RespuestaDto respuestaDto)
        {
            if (!respuestaDto.Error)
                return Ok(respuestaDto);

            var statusCode = respuestaDto.StatusCode >= 400 ? respuestaDto.StatusCode : StatusCodes.Status400BadRequest;
            return StatusCode(statusCode, respuestaDto);
        }

        protected IActionResult BadRequestDto(string mensaje)
        {
            return BadRequest(new RespuestaDto
            {
                StatusCode = 400,
                Error = true,
                Message = mensaje,
                Data = null
            });
        }

        protected IActionResult OkDto(object data)
        {
            return Ok(new RespuestaDto
            {
                Error = false,
                StatusCode = 200,
                Message = "Operación exitosa.",
                Data = data
            });
        }
    }
}
