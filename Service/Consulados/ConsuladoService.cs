using AutoMapper;
using Contracts;
using Contracts.MujeresBuscadoras;
using Service.Contracts.Consulados;
using Shared.DataTransferObjects;
using Shared.DataTransferObjects.Consulados;

namespace Service.Consulados
{
    internal sealed class ConsuladoService : BaseServiceMujeresBuscadoras, IConsuladoService
    {
        public ConsuladoService(
            IRepositoryMujeresBuscadorasManager repository,
            ILoggerManager logger,
            IMapper mapper)
            : base(repository, logger, mapper)
        {
        }

        public async Task<RespuestaDto> GetConsuladosAsync()
        {
            try
            {
                var consulados = await _repository.Consulado.GetConsuladosActivosAsync();
                return CrearRespuesta(_mapper.Map<IEnumerable<ConsuladoDto>>(consulados));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al consultar RUMB.CONSULADO: {ex.Message}", ex);
                return CrearRespuesta(null, 500, true, "Error al consultar los consulados.");
            }
        }
    }
}
