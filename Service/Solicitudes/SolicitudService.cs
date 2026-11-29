using AutoMapper;
using Contracts;
using Contracts.MujeresBuscadoras;
using Entities.Models.MujeresBuscadoras;
using Microsoft.Extensions.Configuration;
using Service.Contracts.Solicitudes;
using Shared.DataTransferObjects;
using Shared.DataTransferObjects.Personas;
using Shared.DataTransferObjects.Solicitudes;
using Shared.Transversal;

namespace Service.Solicitudes
{
    internal sealed class SolicitudService : BaseServiceMujeresBuscadoras, ISolicitudService
    {
        public const string TipoSoporte = "soporte";
        public const string TipoFirma = "firma";

        private readonly IConfiguration _configuration;

        public SolicitudService(
            IRepositoryMujeresBuscadorasManager repository,
            ILoggerManager logger,
            IMapper mapper,
            IConfiguration configuration)
            : base(repository, logger, mapper)
        {
            _configuration = configuration;
        }

        public async Task<RespuestaDto> GetSolicitudesAsync(SolicitudFiltroDto filtro)
        {
            try
            {
                if (filtro is null)
                    return CrearRespuesta(null, 400, true, "El objeto SolicitudFiltroDto no puede ser nulo.");

                var parametros = LectorParametrosRumb.Leer(_configuration);
                var resultado = await _repository.Solicitud.GetSolicitudesByFiltroAsync(filtro, parametros);
                // Nombres como en mi-personas (Maria Del Carmen) y número con guiones como en la colilla.
                resultado.Items = resultado.Items
                    .Select(s => s with
                    {
                        NumeroSolicitudColilla = GeneradorNumeroSolicitud.Formatear(s.NumeroSolicitud, s.UsrCrea),
                        PrimerNombre = FormatoTexto.NombrePropio(s.PrimerNombre),
                        SegundoNombre = FormatoTexto.NombrePropio(s.SegundoNombre),
                        PrimerApellido = FormatoTexto.NombrePropio(s.PrimerApellido),
                        SegundoApellido = FormatoTexto.NombrePropio(s.SegundoApellido)
                    })
                    .ToList();
                return CrearRespuesta(resultado);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al consultar la bandeja de solicitudes: {ex.Message}", ex);
                return CrearRespuesta(null, 500, true, "Error al consultar la bandeja de solicitudes.");
            }
        }

        public async Task<RespuestaDto> GetSolicitudAsync(long idSolicitud)
        {
            try
            {
                var solicitud = await _repository.Solicitud.GetSolicitudAsync(idSolicitud, trackChanges: false);
                if (solicitud is null)
                    return CrearRespuesta(null, 404, true, $"La solicitud con id: {idSolicitud} no existe.");

                // Las personas se identifican por PER_ID: su documento, nombres y fecha de nacimiento están en MI_PERSONAS.
                var perIds = solicitud.PersonaAfectadas.Select(p => p.PerId)
                    .Concat(solicitud.RolPersonaSolicitudes.Select(r => r.PerId))
                    .Distinct()
                    .ToList();
                var personas = (await _repository.MiPersona.GetPersonasAsync(perIds)).ToList();
                var contactos = await _repository.DatosContacto.GetContactosVigentesAsync(perIds, trackChanges: false);

                var solicitudDto = _mapper.Map<SolicitudDto>(solicitud) with
                {
                    NumeroSolicitudColilla = GeneradorNumeroSolicitud.Formatear(solicitud.NumFud, solicitud.UsrCrea),
                    Personas = _mapper.Map<IEnumerable<MiPersonaDto>>(personas),
                    DatosContactos = _mapper.Map<IEnumerable<DatosContactoDto>>(contactos),
                    Funcionario = await GetFuncionarioAsync(solicitud, personas)
                };
                return CrearRespuesta(solicitudDto);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al consultar la solicitud {idSolicitud}: {ex.Message}", ex);
                return CrearRespuesta(null, 500, true, "Error al consultar la solicitud.");
            }
        }

        /// <summary>
        /// Funcionario de la Sección 7 D.2: la persona con el rol funcionario, con su nombre de RUMB.FUNCIONARIO o, si no
        /// está registrado, el de MI_PERSONAS.
        /// </summary>
        private async Task<FuncionarioDto?> GetFuncionarioAsync(Solicitud solicitud, IReadOnlyCollection<MiPersona> personas)
        {
            var idRolFuncionario = LectorParametrosRumb.Leer(_configuration).IdRolFuncionario;
            var rol = solicitud.RolPersonaSolicitudes.FirstOrDefault(r => r.IdRolPersona == idRolFuncionario);
            var maestro = rol is null ? null : personas.FirstOrDefault(p => p.PerId == rol.PerId);
            if (maestro?.PerTipodoc is not long tipo || string.IsNullOrWhiteSpace(maestro.PerDocumento))
                return null;

            var funcionario = await _repository.Funcionario.GetFuncionarioByDocAsync(tipo, maestro.PerDocumento, trackChanges: false);
            return new FuncionarioDto
            {
                IdFuncionario = funcionario?.IdFuncionario,
                IdTipoDoc = tipo,
                NumDoc = maestro.PerDocumento,
                NombresApellidos = funcionario?.NombresApellidos ?? string.Join(" ",
                    new[] { maestro.PerNombre1, maestro.PerNombre2, maestro.PerApellido1, maestro.PerApellido2 }
                        .Where(n => !string.IsNullOrWhiteSpace(n))
                        .Select(n => FormatoTexto.NombrePropio(n)))
            };
        }

        public async Task<RespuestaDto> GetDocumentoAsync(long idSolicitud, string tipo, long idDocumento)
        {
            try
            {
                string? ruta, nombre, tipoContenido;
                switch (tipo?.ToLowerInvariant())
                {
                    case TipoSoporte:
                        var soporte = await _repository.Solicitud.GetDocumentoAportadoAsync(idSolicitud, idDocumento);
                        (ruta, nombre, tipoContenido) = (soporte?.UrlDocumento, soporte?.NomDocumento, soporte?.TipoContenido);
                        break;
                    case TipoFirma:
                        var firma = await _repository.Solicitud.GetAutenticacionAsync(idSolicitud, idDocumento);
                        (ruta, nombre, tipoContenido) = (firma?.UrlDocumento, firma?.NomDocumento, firma?.TipoContenido);
                        break;
                    default:
                        return CrearRespuesta(null, 400, true, $"El tipo de documento debe ser \"{TipoSoporte}\" o \"{TipoFirma}\".");
                }

                // La ruta la arma el backend al transmitir; se rechaza cualquier ruta que intente salir del directorio base.
                if (string.IsNullOrWhiteSpace(ruta) || ruta.Contains("..") || Path.IsPathRooted(ruta))
                    return CrearRespuesta(null, 404, true, "El documento no existe.");

                byte[] contenido;
                try
                {
                    await using var archivo = _repository.File.GetFile(ruta);
                    using var memoria = new MemoryStream();
                    await archivo.CopyToAsync(memoria);
                    contenido = memoria.ToArray();
                }
                catch (FileNotFoundException)
                {
                    return CrearRespuesta(null, 404, true, "El archivo del documento no se encuentra en el servidor.");
                }
                catch (DirectoryNotFoundException)
                {
                    return CrearRespuesta(null, 404, true, "El archivo del documento no se encuentra en el servidor.");
                }

                var nombreArchivo = string.IsNullOrWhiteSpace(nombre) ? Path.GetFileName(ruta) : nombre;
                return CrearRespuesta(new DocumentoDescargaDto(
                    nombreArchivo,
                    tipoContenido ?? TiposArchivo.Obtener(ruta) ?? "application/octet-stream",
                    contenido));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al descargar el documento {tipo} {idDocumento} de la solicitud {idSolicitud}: {ex.Message}", ex);
                return CrearRespuesta(null, 500, true, "Error al descargar el documento.");
            }
        }
    }
}
