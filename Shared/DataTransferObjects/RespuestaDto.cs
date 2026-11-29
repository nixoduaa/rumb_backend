using System.Text.Json;

namespace Shared.DataTransferObjects
{
    public class RespuestaDto
    {
        /// <summary>
        /// Se establece en true cuando ha ocurrido un error, de lo contrario es false
        /// </summary>
        public bool Error { get; set; }
        /// <summary>
        /// Contiene el código de estado de la respuesta, los códigos de estado de respuesta HTTP indican si se ha completado satisfactoriamente una solicitud HTTP específica.
        /// </summary>
        public int StatusCode { get; set; }
        /// <summary>
        /// Contiene el mensaje de respuesta de la solicitud. Cuando ocurre un error esta propiedad contiene valor.
        /// </summary>
        public string? Message { get; set; }
        /// <summary>
        /// Objeto con información de respuesta según solicitud.
        /// </summary>
        public object? Data { get; set; }

        public override string ToString() => JsonSerializer.Serialize(this);
    }
}
