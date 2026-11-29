namespace Entities.Exceptions.Solicitudes
{
    public sealed class SolicitudNotFoundException : NotFoundException
    {
        public SolicitudNotFoundException(long idSolicitud) : base($"La solicitud con id: {idSolicitud} no existe en la base de datos.")
        {
        }
    }
}
