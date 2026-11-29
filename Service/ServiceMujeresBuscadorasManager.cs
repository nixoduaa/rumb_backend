using AutoMapper;
using Contracts;
using Contracts.MujeresBuscadoras;
using Microsoft.Extensions.Configuration;
using Service.Borradores;
using Service.Consulados;
using Service.Contracts;
using Service.Contracts.Borradores;
using Service.Contracts.Consulados;
using Service.Contracts.Devoluciones;
using Service.Contracts.Personas;
using Service.Personas;
using Service.Contracts.Solicitudes;
using Service.Contracts.Valoracion;
using Service.Devoluciones;
using Service.Solicitudes;
using Service.Valoracion;

namespace Service
{
    public sealed class ServiceMujeresBuscadorasManager : IServiceMujeresBuscadorasManager
    {
        private readonly Lazy<ISolicitudService> _solicitudService;
        private readonly Lazy<ITransmisionService> _transmisionService;
        private readonly Lazy<IBorradorService> _borradorService;
        private readonly Lazy<IPersonaService> _personaService;
        private readonly Lazy<IConsuladoService> _consuladoService;
        private readonly Lazy<IValoracionService> _valoracionService;
        private readonly Lazy<IDevolucionService> _devolucionService;

        public ServiceMujeresBuscadorasManager(IRepositoryMujeresBuscadorasManager repositoryManager,
            ILoggerManager logger,
            IMapper mapper,
            IConfiguration configuration)
        {
            _solicitudService = new Lazy<ISolicitudService>(() => new SolicitudService(repositoryManager, logger, mapper, configuration));
            _transmisionService = new Lazy<ITransmisionService>(() => new TransmisionService(repositoryManager, logger, mapper, configuration));
            _borradorService = new Lazy<IBorradorService>(() => new BorradorService(repositoryManager, logger, mapper, configuration));
            _personaService = new Lazy<IPersonaService>(() => new PersonaService(repositoryManager, logger, mapper));
            _consuladoService = new Lazy<IConsuladoService>(() => new ConsuladoService(repositoryManager, logger, mapper));
            _valoracionService = new Lazy<IValoracionService>(() => new ValoracionService(repositoryManager, logger, mapper));
            _devolucionService = new Lazy<IDevolucionService>(() => new DevolucionService(repositoryManager, logger, mapper));
        }

        public ISolicitudService SolicitudService => _solicitudService.Value;
        public ITransmisionService TransmisionService => _transmisionService.Value;
        public IBorradorService BorradorService => _borradorService.Value;
        public IPersonaService PersonaService => _personaService.Value;
        public IConsuladoService ConsuladoService => _consuladoService.Value;
        public IValoracionService ValoracionService => _valoracionService.Value;
        public IDevolucionService DevolucionService => _devolucionService.Value;
    }
}
