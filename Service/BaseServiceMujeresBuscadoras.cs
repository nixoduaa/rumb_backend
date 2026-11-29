using AutoMapper;
using Contracts;
using Contracts.MujeresBuscadoras;
using Shared.DataTransferObjects;

namespace Service
{
    public abstract class BaseServiceMujeresBuscadoras
    {
        protected readonly IRepositoryMujeresBuscadorasManager _repository;
        protected readonly ILoggerManager _logger;
        protected readonly IMapper _mapper;

        public BaseServiceMujeresBuscadoras(IRepositoryMujeresBuscadorasManager repository, ILoggerManager logger, IMapper mapper)
        {
            _repository = repository;
            _logger = logger;
            _mapper = mapper;
        }

        protected static RespuestaDto CrearRespuesta(object? data, int statusCode = 200, bool error = false, string message = "")
        {
            return new RespuestaDto
            {
                Error = error,
                StatusCode = statusCode,
                Message = message,
                Data = data
            };
        }
    }
}
