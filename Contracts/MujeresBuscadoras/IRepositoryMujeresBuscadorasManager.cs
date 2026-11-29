namespace Contracts.MujeresBuscadoras
{
    /// <summary>
    /// Punto único de acceso a los repositorios del esquema de Mujeres Buscadoras.
    /// Cada repositorio nuevo se expone aquí como propiedad (ej. ISolicitudRepository Solicitud { get; }).
    /// </summary>
    public interface IRepositoryMujeresBuscadorasManager
    {
        ISolicitudRepository Solicitud { get; }
        IPreguntaRepository Pregunta { get; }
        IRolPersonaSolicitudRepository RolPersonaSolicitud { get; }
        IDatosContactoRepository DatosContacto { get; }
        IMiPersonaRepository MiPersona { get; }
        IFuncionarioRepository Funcionario { get; }
        IConsuladoRepository Consulado { get; }
        ISolicitudBorradorRepository SolicitudBorrador { get; }
        ISolicitudBorradorArchivoRepository SolicitudBorradorArchivo { get; }
        IFileRepository File { get; }
        Task SaveAsync();

        /// <summary>
        /// Guarda los cambios y devuelve false si otro proceso modificó el registro (control de concurrencia).
        /// </summary>
        Task<bool> SaveConConcurrenciaAsync();

        /// <summary>
        /// Ejecuta varias operaciones (con sus SaveAsync) en una sola transacción de base de datos.
        /// Si la operación lanza una excepción, la transacción se revierte.
        /// </summary>
        Task EjecutarEnTransaccionAsync(Func<Task> operacion);
    }
}
