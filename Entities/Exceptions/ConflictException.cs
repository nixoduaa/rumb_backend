namespace Entities.Exceptions
{
    /// <summary>
    /// Excepción base para operaciones que chocan con el estado actual del recurso
    /// (por ejemplo, una transición de estado inválida). El middleware global la traduce a HTTP 409.
    /// </summary>
    public abstract class ConflictException : Exception
    {
        protected ConflictException(string message) : base(message)
        {
        }
    }
}
