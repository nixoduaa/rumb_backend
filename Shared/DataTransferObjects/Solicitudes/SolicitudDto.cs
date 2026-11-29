using Shared.DataTransferObjects.Personas;

namespace Shared.DataTransferObjects.Solicitudes
{
    /// <summary>
    /// Solicitud transmitida completa, con las tablas que la componen. Tabla RUMB.SOLICITUD.
    /// </summary>
    public record SolicitudDto
    {
        public long IdSolicitud { get; init; }

        /// <summary>
        /// Catálogo 356 de Transversal: 357 Web, 358 Móvil.
        /// </summary>
        public long IdTipoSolicitud { get; init; }

        /// <summary>
        /// Número único de la solicitud, sin guiones (NUM_FUD = CODIGO_VALIDACION).
        /// </summary>
        public string NumFud { get; init; } = string.Empty;

        /// <summary>
        /// El mismo número con guiones, como en la colilla. Lo agrega el servicio.
        /// </summary>
        public string NumeroSolicitudColilla { get; init; } = string.Empty;

        public long IdPaisDeclara { get; init; }

        /// <summary>
        /// Subdivisión del país (SubdivisionPais.Id de Transversal).
        /// </summary>
        public long IdDptoDeclara { get; init; }

        /// <summary>
        /// Ciudad (Ciudad.Id de Transversal).
        /// </summary>
        public long IdMpioDeclara { get; init; }

        public long IdEntidadAtiende { get; init; }

        public DateTime FecDeclara { get; init; }

        public long? IdConsulado { get; init; }

        public bool IndInterprete { get; init; }

        public long? IdTipoInterprete { get; init; }

        public string? OtroInterprete { get; init; }

        public long? IdTipoApoyo { get; init; }

        public string? InstAutoridadCompetente { get; init; }

        public bool IndAutSms { get; init; }

        public bool IndAutoCorreo { get; init; }

        public bool IndMsvTelefonoFijo { get; init; }

        public bool IndAutNotifElec { get; init; }

        public bool? IndAutUsoDatos { get; init; }

        /// <summary>
        /// Fecha de transmisión.
        /// </summary>
        public DateTime FecCrea { get; init; }

        /// <summary>
        /// Vivanto ID del funcionario que transmitió.
        /// </summary>
        public long UsrCrea { get; init; }

        public IEnumerable<PersonaAfectadaDto> PersonaAfectadas { get; init; } = [];

        public IEnumerable<RolPersonaSolicitudDto> RolPersonaSolicitudes { get; init; } = [];

        /// <summary>
        /// Datos de contacto guardados al transmitir (por PER_ID, fecha y usuario de la transmisión). Los agrega el servicio.
        /// </summary>
        public IEnumerable<DatosContactoDto> DatosContactos { get; init; } = [];

        public InfComplementariaDto? InfComplementaria { get; init; }

        public VerificaProcedDto? VerificaProced { get; init; }

        public IEnumerable<DocumentoAportadoDto> DocumentoAportados { get; init; } = [];

        /// <summary>
        /// Firmas y huellas de las personas de ROL_PERSONA_SOLICITUD, incluido el funcionario (rol 347).
        /// </summary>
        public IEnumerable<AutenticacionSolicitudDto> AutenticacionSolicitudes { get; init; } = [];

        /// <summary>
        /// Funcionario de la Sección 7 D.2 (RUMB.FUNCIONARIO). Lo agrega el servicio.
        /// </summary>
        public FuncionarioDto? Funcionario { get; init; }

        public IEnumerable<EstadoSolicitudDto> EstadoSolicitudes { get; init; } = [];

        /// <summary>
        /// Identificación de cada PER_ID de la solicitud en MI_PERSONAS. La agrega el servicio.
        /// </summary>
        public IEnumerable<MiPersonaDto> Personas { get; init; } = [];
    }
}
