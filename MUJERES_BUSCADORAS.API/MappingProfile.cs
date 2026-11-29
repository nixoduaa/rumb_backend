using AutoMapper;
using Entities.Models.MujeresBuscadoras;
using Shared.DataTransferObjects.Borradores;
using Shared.DataTransferObjects.Consulados;
using Shared.DataTransferObjects.Personas;
using Shared.DataTransferObjects.Solicitudes;
using Shared.Transversal;

namespace MUJERES_BUSCADORAS.API
{
    /// <summary>
    /// Mapeos entidad - DTO de AutoMapper.
    /// Los DTO de entrada se aplican a las entidades en los servicios, campo por campo (ver ConstructorSolicitud).
    /// </summary>
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // ---- Personas (RUV_TRANSVERSALES.MI_PERSONAS)

            CreateMap<MiPersona, MiPersonaDto>()
                .ForMember(d => d.IdTipoDocumento, o => o.MapFrom(s => s.PerTipodoc))
                .ForMember(d => d.NumeroDocumento, o => o.MapFrom(s => s.PerDocumento))
                .ForMember(d => d.PrimerNombre, o => o.MapFrom(s => FormatoTexto.NombrePropio(s.PerNombre1)))
                .ForMember(d => d.SegundoNombre, o => o.MapFrom(s => FormatoTexto.NombrePropio(s.PerNombre2)))
                .ForMember(d => d.PrimerApellido, o => o.MapFrom(s => FormatoTexto.NombrePropio(s.PerApellido1)))
                .ForMember(d => d.SegundoApellido, o => o.MapFrom(s => FormatoTexto.NombrePropio(s.PerApellido2)))
                .ForMember(d => d.FechaNacimiento, o => o.MapFrom(s => s.PerFchNacimiento));

            // ---- Consulados (RUMB.CONSULADO)

            CreateMap<Consulado, ConsuladoDto>();

            // ---- Borradores

            CreateMap<SolicitudBorrador, BorradorDto>()
                .ForMember(d => d.FechaCreacion, o => o.MapFrom(s => s.FecCrea))
                .ForMember(d => d.FechaModificacion, o => o.MapFrom(s => s.FecModifica))
                .ForMember(d => d.FechaVencimiento, o => o.MapFrom(s => s.FecVence))
                .ForMember(d => d.Documento, o => o.Ignore())
                .ForMember(d => d.DiasRestantes, o => o.Ignore());

            CreateMap<SolicitudBorradorArchivo, BorradorArchivoDto>();

            CreateMap<SolicitudBorradorArchivo, BorradorArchivoDescargaDto>();

            // ---- Solicitudes transmitidas (consulta y colilla)

            CreateMap<Solicitud, SolicitudDto>()
                .ForMember(d => d.NumeroSolicitudColilla, o => o.Ignore())
                .ForMember(d => d.Personas, o => o.Ignore())
                .ForMember(d => d.DatosContactos, o => o.Ignore())
                .ForMember(d => d.Funcionario, o => o.Ignore())
                .ForMember(d => d.AutenticacionSolicitudes, o => o.MapFrom(s => s.RolPersonaSolicitudes.SelectMany(r => r.AutenticacionSolicitudes)));
            CreateMap<PersonaAfectada, PersonaAfectadaDto>();
            CreateMap<CaractDif, CaractDifDto>();
            CreateMap<CaractDiscapacidad, CaractDiscapacidadDto>();
            CreateMap<CaractActividadLabor, CaractActividadLaborDto>();
            CreateMap<CaractRolComunidad, CaractRolComunidadDto>();
            CreateMap<LugarOcurrencia, LugarOcurrenciaDto>();
            CreateMap<EstadoActual, EstadoActualDto>();
            CreateMap<LaboresBusqueda, LaboresBusquedaDto>();
            CreateMap<LaboresBusquedaResp, LaboresBusquedaRespDto>();
            CreateMap<ViolenciaSobreviniente, ViolenciaSobrevinienteDto>();
            CreateMap<ViolenciaSobrevinienteResp, ViolenciaSobrevinienteRespDto>();
            CreateMap<DanosPercibidos, DanosPercibidosDto>();
            CreateMap<RolPersonaSolicitud, RolPersonaSolicitudDto>();
            CreateMap<DatosContacto, DatosContactoDto>();
            CreateMap<InfComplementaria, InfComplementariaDto>();
            CreateMap<VerificaProced, VerificaProcedDto>();
            CreateMap<DocumentoAportado, DocumentoAportadoDto>();
            CreateMap<AutenticacionSolicitud, AutenticacionSolicitudDto>()
                .ForMember(d => d.IdRolFirmante, o => o.MapFrom(s => s.IdPersonaSolicitudNavigation != null ? s.IdPersonaSolicitudNavigation.IdRolPersona : 0));
            CreateMap<EstadoSolicitud, EstadoSolicitudDto>();
        }
    }
}
