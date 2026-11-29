using System.ComponentModel.DataAnnotations;

namespace Shared.DataTransferObjects.Solicitudes.Transmision
{
    internal static class Mensajes
    {
        public const string Obligatorio = "es obligatorio.";
        public const string Largo = "admite máximo {1} caracteres.";
        public const string Positivo = "debe ser mayor a 0.";
    }

    /// <summary>
    /// Formulario completo que el front transmite (parte "Datos" del multipart).
    /// El front ya resolvió los catálogos: cada respuesta llega con el id de RUMB.PREGUNTA y el id de
    /// COMPONENTES_VIVANTO.DIST_CATALOGO. Los archivos llegan aparte, cada uno con su clave como nombre de campo.
    /// </summary>
    public record TransmisionSolicitudDto
    {
        /// <summary>Vivanto ID del funcionario que transmite (USR_CREA de todas las filas).</summary>
        [Required(ErrorMessage = Mensajes.Obligatorio), Range(1, long.MaxValue, ErrorMessage = Mensajes.Positivo)]
        public long? IdUsuario { get; init; }

        /// <summary>Borrador de origen (b-N). Si llega, se elimina en la misma transacción.</summary>
        public long? IdBorrador { get; init; }

        /// <summary>Tipo de solicitud: 357 Web (catálogo 356).</summary>
        [Required(ErrorMessage = Mensajes.Obligatorio)]
        public long? IdTipoSolicitud { get; init; }

        [Required(ErrorMessage = Mensajes.Obligatorio)]
        public DatosSolicitudTransmisionDto? Solicitud { get; init; }

        [Required(ErrorMessage = Mensajes.Obligatorio), MinLength(1, ErrorMessage = Mensajes.Obligatorio)]
        public List<PersonaTransmisionDto> Personas { get; init; } = [];

        public List<DesaparecidaTransmisionDto> Desaparecidas { get; init; } = [];

        [Required(ErrorMessage = Mensajes.Obligatorio)]
        public LaboresBusquedaTransmisionDto? LaboresBusqueda { get; init; }

        [Required(ErrorMessage = Mensajes.Obligatorio)]
        public ViolenciasTransmisionDto? Violencias { get; init; }

        /// <summary>Sección 5 D (DANOS_PERCIBIDOS).</summary>
        public List<RespuestaTransmisionDto> Danos { get; init; } = [];

        /// <summary>Sección 6 (INF_COMPLEMENTARIA). Vacía si no se diligenció.</summary>
        [MaxLength(2000, ErrorMessage = Mensajes.Largo)]
        public string? InformacionComplementaria { get; init; }

        [Required(ErrorMessage = Mensajes.Obligatorio)]
        public VerificacionTransmisionDto? Verificacion { get; init; }

        public List<FirmaTransmisionDto> Firmas { get; init; } = [];

        public List<SoporteTransmisionDto> Soportes { get; init; } = [];
    }

    /// <summary>
    /// Sección 1 (SOLICITUD). Lugar con ids de Transversal: país, subdivisión (departamento) y ciudad (municipio).
    /// </summary>
    public record DatosSolicitudTransmisionDto
    {
        [Required(ErrorMessage = Mensajes.Obligatorio)] public long? IdPais { get; init; }
        [Required(ErrorMessage = Mensajes.Obligatorio)] public long? IdDepartamento { get; init; }
        [Required(ErrorMessage = Mensajes.Obligatorio)] public long? IdMunicipio { get; init; }
        [Required(ErrorMessage = Mensajes.Obligatorio)] public long? IdEntidadAtiende { get; init; }
        /// <summary>La entidad, cuando la solicitud se toma en un consulado.</summary>
        public long? IdConsulado { get; init; }
        [Required(ErrorMessage = Mensajes.Obligatorio)] public DateTime? FechaDeclara { get; init; }
        public bool IndInterprete { get; init; }
        public long? IdTipoInterprete { get; init; }
        [MaxLength(100, ErrorMessage = Mensajes.Largo)] public string? OtroInterprete { get; init; }
        public long? IdTipoApoyo { get; init; }
        [MaxLength(100, ErrorMessage = Mensajes.Largo)] public string? InstAutoridadCompetente { get; init; }
        public bool IndAutSms { get; init; }
        public bool IndAutoCorreo { get; init; }
        public bool IndMsvTelefonoFijo { get; init; }
        public bool IndAutNotifElec { get; init; }
        public bool? IndAutUsoDatos { get; init; }
    }

    /// <summary>
    /// Persona de la solicitud: la solicitante, cada persona de la Sección 2 y el intérprete o apoyo.
    /// El funcionario no va aquí: sus datos van en <see cref="VerificacionTransmisionDto"/>.
    /// </summary>
    public record PersonaTransmisionDto
    {
        /// <summary>Clave de la persona en el formulario (por ejemplo "solicitante", "p-xyz" o "apoyo").</summary>
        [Required(ErrorMessage = Mensajes.Obligatorio), MaxLength(100, ErrorMessage = Mensajes.Largo)]
        public string? Clave { get; init; }

        /// <summary>
        /// PER_ID de RUV_TRANSVERSALES.MI_PERSONAS si el front encontró a la persona. Vacío: al transmitir se busca por
        /// documento y, si no está, se crea con los datos de identificación de abajo.
        /// </summary>
        [Range(1, long.MaxValue, ErrorMessage = Mensajes.Positivo)]
        public long? PerId { get; init; }

        /// <summary>Tipo de documento: catálogo de Transversal, padre 1. Obligatorio si no llega PerId.</summary>
        public long? IdTipoDocumento { get; init; }

        [MaxLength(50, ErrorMessage = Mensajes.Largo)] public string? NumeroDocumento { get; init; }
        [MaxLength(75, ErrorMessage = Mensajes.Largo)] public string? PrimerNombre { get; init; }
        [MaxLength(75, ErrorMessage = Mensajes.Largo)] public string? SegundoNombre { get; init; }
        [MaxLength(75, ErrorMessage = Mensajes.Largo)] public string? PrimerApellido { get; init; }
        [MaxLength(75, ErrorMessage = Mensajes.Largo)] public string? SegundoApellido { get; init; }

        /// <summary>Roles de la persona (catálogo 343). Una fila de ROL_PERSONA_SOLICITUD por rol.</summary>
        [MinLength(1, ErrorMessage = Mensajes.Obligatorio)]
        public List<long> IdsRol { get; init; } = [];

        public bool EsSolicitante { get; init; }

        /// <summary>Número consecutivo de la persona en la Sección 2 (1 = solicitante).</summary>
        public int? NumConsecutivo { get; init; }

        [MaxLength(200, ErrorMessage = Mensajes.Largo)] public string? NombreIdentitario { get; init; }
        public DateTime? FechaNacimiento { get; init; }
        public long? IdPaisNacionalidad { get; init; }

        /// <summary>Solo para las personas de la Sección 2 (incluida la solicitante): CARACT_DIF.</summary>
        public CaracterizacionTransmisionDto? Caracterizacion { get; init; }

        /// <summary>Contactos (DATOS_CONTACTO) de la solicitante y del apoyo.</summary>
        public List<ContactoTransmisionDto> Contactos { get; init; } = [];
    }

    public record CaracterizacionTransmisionDto
    {
        [Required(ErrorMessage = Mensajes.Obligatorio)] public long? IdRelacionPersona { get; init; }
        [Required(ErrorMessage = Mensajes.Obligatorio)] public long? IdSexo { get; init; }
        [Required(ErrorMessage = Mensajes.Obligatorio)] public long? IdOrientacionSexual { get; init; }
        [Required(ErrorMessage = Mensajes.Obligatorio)] public long? IdIdentidadGenero { get; init; }
        public bool IndCampesino { get; init; }
        public bool IndCabezaFamilia { get; init; }
        public bool IndGestanteLactante { get; init; }
        /// <summary>Una fila de CARACT_ACTIVIDAD_LABOR por actividad, labor u oficio.</summary>
        public List<long> ActividadesLabor { get; init; } = [];
        [MaxLength(500, ErrorMessage = Mensajes.Largo)] public string? DescActividadOtra { get; init; }
        public bool? IndPersonaCuidadora { get; init; }
        /// <summary>Una fila de CARACT_ROL_COMUNIDAD por rol en la comunidad.</summary>
        public List<long> RolesComunidad { get; init; } = [];
        [MaxLength(500, ErrorMessage = Mensajes.Largo)] public string? DescRolOtro { get; init; }
        public long? IdRegimenEsp { get; init; }
        public bool IndPersonaDesaparecida { get; init; }
        [Required(ErrorMessage = Mensajes.Obligatorio)] public long? IdPertenenciaEtnica { get; init; }
        /// <summary>Negro(a) o Afrocolombiano(a), Palenquero o Raizal: comunidad, consejo comunitario y/o organización.</summary>
        [MaxLength(200, ErrorMessage = Mensajes.Largo)] public string? NomConseOrganiComuni { get; init; }
        /// <summary>Gitano(a) Rrom: kumpania y/o vitsa.</summary>
        [MaxLength(200, ErrorMessage = Mensajes.Largo)] public string? NomKumpaniaVitsa { get; init; }
        /// <summary>Indígena: resguardo, pueblo indígena y/o comunidad.</summary>
        [MaxLength(200, ErrorMessage = Mensajes.Largo)] public string? NomPuebloResguardo { get; init; }
        /// <summary>Una fila de CARACT_DISCAPACIDAD por discapacidad.</summary>
        public List<long> Discapacidades { get; init; } = [];
    }

    public record ContactoTransmisionDto
    {
        public long? IdTipoContacto { get; init; }
        public long? IdPais { get; init; }
        public long? IdDepartamento { get; init; }
        public long? IdMunicipio { get; init; }
        [MaxLength(200, ErrorMessage = Mensajes.Largo)] public string? Barrio { get; init; }
        [MaxLength(200, ErrorMessage = Mensajes.Largo)] public string? Vereda { get; init; }
        [MaxLength(200, ErrorMessage = Mensajes.Largo)] public string? Localidad { get; init; }
        [MaxLength(100, ErrorMessage = Mensajes.Largo)] public string? Direccion { get; init; }
        [MaxLength(5, ErrorMessage = Mensajes.Largo)] public string? IndicativoInternacional { get; init; }
        [MaxLength(20, ErrorMessage = Mensajes.Largo)] public string? Fijo { get; init; }
        [MaxLength(20, ErrorMessage = Mensajes.Largo)] public string? Celular { get; init; }
        [MaxLength(100, ErrorMessage = Mensajes.Largo)] public string? Correo { get; init; }
    }

    /// <summary>Respuesta de una pregunta de RUMB.PREGUNTA.</summary>
    public record RespuestaTransmisionDto
    {
        [Required(ErrorMessage = Mensajes.Obligatorio)] public long? IdPregunta { get; init; }
        /// <summary>Id de DIST_CATALOGO (361 Sí, 362 No, 370 NS/NR, 372 solo texto, 283-285, 287-290 u opción de catálogo).</summary>
        [Required(ErrorMessage = Mensajes.Obligatorio)] public long? IdRespuesta { get; init; }
        [MaxLength(500, ErrorMessage = Mensajes.Largo)] public string? Descripcion { get; init; }
    }

    /// <summary>Sección 3, una por persona desaparecida (LUGAR_OCURRENCIA y ESTADO_ACTUAL).</summary>
    public record DesaparecidaTransmisionDto
    {
        [Required(ErrorMessage = Mensajes.Obligatorio)] public string? ClavePersona { get; init; }
        public long? IdTipoTerritorio { get; init; }
        public long? IdPais { get; init; }
        public long? IdDepartamento { get; init; }
        public long? IdMunicipio { get; init; }
        public List<RespuestaTransmisionDto> Respuestas { get; init; } = [];
    }

    /// <summary>Sección 4 A (LABORES_BUSQUEDA) y respuestas de 4 B a G y 5 A (LABORES_BUSQUEDA_RESP).</summary>
    public record LaboresBusquedaTransmisionDto
    {
        public bool IndContinuaBusqueda { get; init; }
        public DateTime? FecInicioBusqueda { get; init; }
        public long? IdPaisInicio { get; init; }
        public long? IdDptoInicio { get; init; }
        public long? IdMpioInicio { get; init; }
        public bool? IndPerteneceOrganizacion { get; init; }
        [MaxLength(200, ErrorMessage = Mensajes.Largo)] public string? NomOrganizacionPertenece { get; init; }
        public bool? IndAcompanadaBusqueda { get; init; }
        [MaxLength(200, ErrorMessage = Mensajes.Largo)] public string? NomOrganizacionAcompana { get; init; }
        public List<RespuestaTransmisionDto> Respuestas { get; init; } = [];
    }

    /// <summary>Sección 5 B y C (VIOLENCIA_SOBREVINIENTE y VIOLENCIA_SOBREVINIENTE_RESP).</summary>
    public record ViolenciasTransmisionDto
    {
        /// <summary>"Entidad a la que acudió" de la violencia institucional.</summary>
        [MaxLength(200, ErrorMessage = Mensajes.Largo)] public string? NomEntidadAcudio { get; init; }
        public List<RespuestaTransmisionDto> Respuestas { get; init; } = [];
    }

    /// <summary>Sección 7 (VERIFICA_PROCED), con los datos del funcionario.</summary>
    public record VerificacionTransmisionDto
    {
        public bool? IndEnmendarCorreg { get; init; }
        [MaxLength(2000, ErrorMessage = Mensajes.Largo)] public string? DescEnmendarCorrige { get; init; }
        public bool IndAgregaComplement { get; init; }
        [MaxLength(2000, ErrorMessage = Mensajes.Largo)] public string? DescAgregaComplement { get; init; }
        public int? CntDocsAportados { get; init; }
        public int? CntSoportes { get; init; }
        [MaxLength(200, ErrorMessage = Mensajes.Largo)] public string? DescSoportes { get; init; }
        public int? CntTotalFolios { get; init; }
        [Required(ErrorMessage = Mensajes.Obligatorio), MaxLength(200, ErrorMessage = Mensajes.Largo)] public string? CargoFuncionario { get; init; }
        public bool? IndLeyoSolicitud { get; init; }
        public bool? IndIncluyoCorrec { get; init; }
        public bool? IndOrientaTramite { get; init; }
        public bool? IndDeclSabeFirmar { get; init; }
        [Required(ErrorMessage = Mensajes.Obligatorio), MaxLength(200, ErrorMessage = Mensajes.Largo)] public string? NomFuncionario { get; init; }
        [Required(ErrorMessage = Mensajes.Obligatorio), MaxLength(20, ErrorMessage = Mensajes.Largo)] public string? NumDocFuncionario { get; init; }
    }

    /// <summary>Firma o huella (AUTENTICACION_SOLICITUD). Una por rol firmante.</summary>
    public record FirmaTransmisionDto
    {
        /// <summary>Rol de quien firma (catálogo 343): 344 solicitante, 345/346/350 apoyo, 347 funcionario.</summary>
        [Required(ErrorMessage = Mensajes.Obligatorio)] public long? IdRolFirmante { get; init; }
        /// <summary>
        /// Persona que firma; vacía para el funcionario, cuya fila de ROL_PERSONA_SOLICITUD (rol 347) crea el backend con
        /// los datos de la Sección 7 D.2.
        /// </summary>
        public string? ClavePersona { get; init; }
        /// <summary>Tipo de firma (catálogo 351): 352, 353, 354 o 355 (huella).</summary>
        [Required(ErrorMessage = Mensajes.Obligatorio)] public long? IdTipoAutenticacion { get; init; }
        [Required(ErrorMessage = Mensajes.Obligatorio)] public string? ClaveArchivo { get; init; }
    }

    /// <summary>Documento soporte de la Sección 7 B (DOCUMENTO_APORTADO).</summary>
    public record SoporteTransmisionDto
    {
        [Required(ErrorMessage = Mensajes.Obligatorio)] public string? ClaveArchivo { get; init; }
    }

    /// <summary>Archivo recibido en el multipart: su clave (nombre del campo), nombre original y contenido.</summary>
    public record ArchivoTransmisionDto(string Clave, string NombreArchivo, byte[] Contenido);

    /// <summary>Resultado de la transmisión.</summary>
    public record TransmisionResultadoDto
    {
        public long IdSolicitud { get; init; }
        /// <summary>NUM_FUD = CODIGO_VALIDACION, sin guiones.</summary>
        public string NumeroSolicitud { get; init; } = string.Empty;
        /// <summary>El mismo número con guiones, como se muestra en la colilla.</summary>
        public string NumeroSolicitudColilla { get; init; } = string.Empty;
        public DateTime FechaTransmision { get; init; }
    }
}
