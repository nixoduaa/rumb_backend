using AutoMapper;
using Contracts;
using Contracts.MujeresBuscadoras;
using Service.Contracts.Valoracion;

namespace Service.Valoracion
{
    internal sealed class ValoracionService : BaseServiceMujeresBuscadoras, IValoracionService
    {
        public ValoracionService(
            IRepositoryMujeresBuscadorasManager repository,
            ILoggerManager logger,
            IMapper mapper)
            : base(repository, logger, mapper)
        {
        }
    }
}
