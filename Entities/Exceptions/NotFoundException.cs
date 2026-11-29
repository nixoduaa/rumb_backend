namespace Entities.Exceptions
{
    /// <summary>
    /// Excepción base para recursos inexistentes. El middleware global la traduce a HTTP 404.
    /// </summary>
    public abstract class NotFoundException : Exception
    {
        protected NotFoundException(string message) : base(message)
        {
        }
    }
}
