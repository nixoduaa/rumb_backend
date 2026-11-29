namespace Entities.Models.MujeresBuscadoras;

/// <summary>
/// Tabla RUMB.SOLICITUD.
/// </summary>
public partial class Solicitud
{
    public long IdSolicitud { get; set; }

    /// <summary>
    /// 1: Web, 2: Móvil
    /// </summary>
    public long IdTipoSolicitud { get; set; }

    public string NumFud { get; set; } = null!;

    /// <summary>
    /// Numero de solicitud. Compuesto por: Numero documento solcitante, dia del mes, hora y minuto, canal : 1 Web, 2 Movil, Modalidad 1 -ON line, 2 OFF line, ID_FUNCIONARIO caracteriza
    /// </summary>
    public string? CodigoValidacion { get; set; }

    public long IdPaisDeclara { get; set; }

    /// <summary>
    /// Sección 1 A, campo lugarDepartamento: departamento en Colombia o subdivisión del país del consulado. Obligatorio.
    /// </summary>
    public long IdDptoDeclara { get; set; }

    /// <summary>
    /// Sección 1 A, campo lugarMunicipio: municipio en Colombia o ciudad del consulado (Transversal). Obligatorio.
    /// </summary>
    public long IdMpioDeclara { get; set; }

    public long? IdCiudad { get; set; }

    /// <summary>
    /// 'FK. Parametro que referencia la entidad DIG_CATALOGO correspondiente a ENTIDAD QUE ATIENDE - ID_PADRE=10.';
    /// </summary>
    public long IdEntidadAtiende { get; set; }

    public DateTime FecDeclara { get; set; }

    public long? IdConsulado { get; set; }

    public bool IndInterprete { get; set; }

    public long? IdTipoInterprete { get; set; }

    public string? OtroInterprete { get; set; }

    public long? IdTipoApoyo { get; set; }

    public string? InstAutoridadCompetente { get; set; }

    public bool IndAutSms { get; set; }

    public bool IndAutoCorreo { get; set; }

    public bool IndMsvTelefonoFijo { get; set; }

    /// <summary>
    /// Sin campo en el formulario: queda vacío.
    /// </summary>
    public bool? IndNotOtroMedio { get; set; }

    public string? DescOtroMedio { get; set; }

    public bool IndAutNotifElec { get; set; }

    public bool? IndAutUsoDatos { get; set; }

    public bool IndActivo { get; set; }

    public DateTime FecCrea { get; set; }

    public long UsrCrea { get; set; }

    public DateTime? FecModifica { get; set; }

    public long? UsrModifica { get; set; }

    public virtual ICollection<DocumentoAportado> DocumentoAportados { get; set; } = new List<DocumentoAportado>();

    public virtual ICollection<EstadoSolicitud> EstadoSolicitudes { get; set; } = new List<EstadoSolicitud>();

    public virtual InfComplementaria? InfComplementaria { get; set; }

    public virtual ICollection<PersonaAfectada> PersonaAfectadas { get; set; } = new List<PersonaAfectada>();

    public virtual ICollection<RolPersonaSolicitud> RolPersonaSolicitudes { get; set; } = new List<RolPersonaSolicitud>();

    public virtual ValoracionSolicitud? ValoracionSolicitud { get; set; }

    public virtual VerificaProced? VerificaProced { get; set; }
}
