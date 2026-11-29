using AutoMapper;
using Contracts;
using Contracts.MujeresBuscadoras;
using Service.Contracts.Devoluciones;

namespace Service.Devoluciones
{
    internal sealed class DevolucionService : BaseServiceMujeresBuscadoras, IDevolucionService
    {
        public DevolucionService(
            IRepositoryMujeresBuscadorasManager repository,
            ILoggerManager logger,
            IMapper mapper)
            : base(repository, logger, mapper)
        {
        }
    }
}
