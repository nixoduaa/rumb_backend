namespace Entities.Exceptions.Solicitudes
{
    public sealed class TransicionEstadoInvalidaException : ConflictException
    {
        public TransicionEstadoInvalidaException(string accion, string estadoActual)
            : base($"La acción '{accion}' no está permitida para una solicitud en estado '{estadoActual}'.")
        {
        }
    }
}
