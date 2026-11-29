using AutoMapper;
using Contracts;
using Contracts.MujeresBuscadoras;
using Service.Contracts.Personas;
using Shared.DataTransferObjects;
using Shared.DataTransferObjects.Personas;

namespace Service.Personas
{
    internal sealed class PersonaService : BaseServiceMujeresBuscadoras, IPersonaService
    {
        public PersonaService(
            IRepositoryMujeresBuscadorasManager repository,
            ILoggerManager logger,
            IMapper mapper)
            : base(repository, logger, mapper)
        {
        }

        public async Task<RespuestaDto> GetMiPersonasByDocAsync(MiPersonaFiltroDto filtro)
        {
            try
            {
                if (filtro is null)
                    return CrearRespuesta(null, 400, true, "El objeto MiPersonaFiltroDto no puede ser nulo.");

                var personas = await _repository.MiPersona.GetMiPersonasByDocAsync(
                    filtro.IdTipoDocumento!.Value, filtro.NumeroDocumento!.Trim());

                var personasDto = _mapper.Map<IEnumerable<MiPersonaDto>>(personas).ToList();
                var mensaje = personasDto.Count == 0 ? "No se encontró la persona en MI_PERSONAS." : string.Empty;

                return CrearRespuesta(personasDto, message: mensaje);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al consultar MI_PERSONAS: {ex.Message}", ex);
                return CrearRespuesta(null, 500, true, "Error al consultar la persona.");
            }
        }
    }
}
