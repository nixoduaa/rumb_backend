namespace Entities.Exceptions
{
    /// <summary>
    /// Excepción base para el incumplimiento de una regla de negocio
    /// (por ejemplo, transmitir sin todas las secciones completas). El middleware global la traduce a HTTP 422.
    /// </summary>
    public abstract class ReglaNegocioException : Exception
    {
        protected ReglaNegocioException(string message) : base(message)
        {
        }
    }
}
