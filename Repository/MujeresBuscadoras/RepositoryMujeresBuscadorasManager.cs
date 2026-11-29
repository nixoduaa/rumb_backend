using Contracts;
using Contracts.MujeresBuscadoras;
using Microsoft.EntityFrameworkCore;

namespace Repository.MujeresBuscadoras
{
    /// <summary>
    /// Expone los repositorios del esquema de Mujeres Buscadoras con inicialización diferida (Lazy)
    /// y confirma los cambios del contexto en una sola unidad de trabajo (SaveAsync).
    /// </summary>
    public sealed class RepositoryMujeresBuscadorasManager : IRepositoryMujeresBuscadorasManager
    {
        private readonly RepositoryMujeresBuscadorasContext _repositoryContext;
        private readonly Lazy<ISolicitudRepository> _solicitudRepository;
        private readonly Lazy<IPreguntaRepository> _preguntaRepository;
        private readonly Lazy<IRolPersonaSolicitudRepository> _rolPersonaSolicitudRepository;
        private readonly Lazy<IDatosContactoRepository> _datosContactoRepository;
        private readonly Lazy<IMiPersonaRepository> _miPersonaRepository;
        private readonly Lazy<IFuncionarioRepository> _funcionarioRepository;
        private readonly Lazy<IConsuladoRepository> _consuladoRepository;
        private readonly Lazy<ISolicitudBorradorRepository> _solicitudBorradorRepository;
        private readonly Lazy<ISolicitudBorradorArchivoRepository> _solicitudBorradorArchivoRepository;

        public RepositoryMujeresBuscadorasManager(RepositoryMujeresBuscadorasContext repositoryContext, IFileRepository fileRepository)
        {
            _repositoryContext = repositoryContext;
            File = fileRepository;

            _solicitudRepository = new Lazy<ISolicitudRepository>(() => new SolicitudRepository(repositoryContext));
            _preguntaRepository = new Lazy<IPreguntaRepository>(() => new PreguntaRepository(repositoryContext));
            _rolPersonaSolicitudRepository = new Lazy<IRolPersonaSolicitudRepository>(() => new RolPersonaSolicitudRepository(repositoryContext));
            _datosContactoRepository = new Lazy<IDatosContactoRepository>(() => new DatosContactoRepository(repositoryContext));
            _miPersonaRepository = new Lazy<IMiPersonaRepository>(() => new MiPersonaRepository(repositoryContext));
            _funcionarioRepository = new Lazy<IFuncionarioRepository>(() => new FuncionarioRepository(repositoryContext));
            _consuladoRepository = new Lazy<IConsuladoRepository>(() => new ConsuladoRepository(repositoryContext));
            _solicitudBorradorRepository = new Lazy<ISolicitudBorradorRepository>(() => new SolicitudBorradorRepository(repositoryContext));
            _solicitudBorradorArchivoRepository = new Lazy<ISolicitudBorradorArchivoRepository>(() => new SolicitudBorradorArchivoRepository(repositoryContext));
        }

        public ISolicitudRepository Solicitud => _solicitudRepository.Value;
        public IPreguntaRepository Pregunta => _preguntaRepository.Value;
        public IRolPersonaSolicitudRepository RolPersonaSolicitud => _rolPersonaSolicitudRepository.Value;
        public IDatosContactoRepository DatosContacto => _datosContactoRepository.Value;
        public IMiPersonaRepository MiPersona => _miPersonaRepository.Value;
        public IFuncionarioRepository Funcionario => _funcionarioRepository.Value;
        public IConsuladoRepository Consulado => _consuladoRepository.Value;
        public ISolicitudBorradorRepository SolicitudBorrador => _solicitudBorradorRepository.Value;
        public ISolicitudBorradorArchivoRepository SolicitudBorradorArchivo => _solicitudBorradorArchivoRepository.Value;
        public IFileRepository File { get; }

        public async Task SaveAsync() => await _repositoryContext.SaveChangesAsync();

        public async Task<bool> SaveConConcurrenciaAsync()
        {
            try
            {
                await _repositoryContext.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                return false;
            }
        }

        public async Task EjecutarEnTransaccionAsync(Func<Task> operacion)
        {
            await using var transaccion = await _repositoryContext.Database.BeginTransactionAsync();
            await operacion();
            await transaccion.CommitAsync();
        }
    }
}
