using Shared.DataTransferObjects;
using Shared.DataTransferObjects.Solicitudes.Transmision;

namespace Service.Contracts.Solicitudes
{
    /// <summary>
    /// Transmisión de una solicitud: el formulario completo pasa a las tablas de RUMB en una sola transacción.
    /// </summary>
    public interface ITransmisionService
    {
        /// <summary>
        /// Valida y guarda la solicitud, sus archivos y su estado; elimina el borrador de origen.
        /// Responde 422 con la lista de errores si algo no es válido y 409 si el número ya existe.
        /// Si tiene éxito, Data es un <see cref="TransmisionResultadoDto"/>.
        /// </summary>
        Task<RespuestaDto> TransmitirAsync(TransmisionSolicitudDto datos, IReadOnlyList<ArchivoTransmisionDto> archivos);
    }
}
