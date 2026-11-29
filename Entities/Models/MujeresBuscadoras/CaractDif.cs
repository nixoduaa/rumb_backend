namespace Entities.Models.MujeresBuscadoras;

/// <summary>
/// Tabla RUMB.CARACT_DIF.
/// </summary>
public partial class CaractDif
{
    /// <summary>
    /// Identificador ?nico de la entidad DIG_CARACT_DIF, generado autom?ticamente por Oracle de forma incremental al crear el registro.
    /// </summary>
    public long IdCaractDif { get; set; }

    /// <summary>
    /// FK. Parametro que referencia la entidad  RUV_TRANSVERSALES.MI_PERSONAS asociado a PER_ID.
    /// </summary>
    public long IdPersonaAfectada { get; set; }

    /// <summary>
    /// N?mero consecutivo de la persona. Debe corresponder al mismo n?mero registrado en el FUD Individual, hoja 2, ?tem 11.
    /// </summary>
    public int NumConsecPersona { get; set; }

    public long IdRelacionPersona { get; set; }

    /// <summary>
    /// FK. Parametro que referencia la entidad DIG_CATALOGO asociado al sexo de la persona
    /// </summary>
    public long IdSexo { get; set; }

    /// <summary>
    /// FK. Parametro que referencia la entidad DIG_CATALOGO asociado a la orientaci?n sexual de la persona
    /// </summary>
    public long IdOrientacionSexual { get; set; }

    /// <summary>
    /// FK. Parametro que referencia la entidad DIG_CATALOGO asociado a la identidad de genero de la persona
    /// </summary>
    public long IdIdentidadGenero { get; set; }

    /// <summary>
    /// Indicador. La persona se identifica como campesino(a): 1 = S?, 0 = No.
    /// </summary>
    public bool IndCampesino { get; set; }

    /// <summary>
    /// Indicador. La persona se identifica como cabeza de familia: 1 = S?, 0 = No.
    /// </summary>
    public bool IndCabezaFamilia { get; set; }

    /// <summary>
    /// Indicador. La persona se encuentra en estado gestante o lactante: 1 = S?, 0 = No.
    /// </summary>
    public bool IndGestanteLactante { get; set; }

    public bool? IndPersonaCuidadora { get; set; }

    public long? IdRegimenEsp { get; set; }

    /// <summary>
    /// Indicador. La persona es buscadora: 1 = S?, 0 = No.
    /// </summary>
    public bool IndPersonaDesaparecida { get; set; }

    /// <summary>
    /// FK. Par?metro que referencia la entidad DIG_CATALOGO, asociado a PERTENENCIA ?TNICA - ID_PADRE = 250.
    /// </summary>
    public long IdPertenenciaEtnica { get; set; }

    /// <summary>
    /// Comunidad, consejo comunitario y/o organización: pertenencia étnica Negro(a) o Afrocolombiano(a), Palenquero o Raizal (Sección 2 D).
    /// </summary>
    public string? NomConseOrganiComuni { get; set; }

    /// <summary>
    /// Kumpania y/o vitsa: pertenencia étnica Gitano(a) Rrom (Sección 2 D).
    /// </summary>
    public string? NomKumpaniaVitsa { get; set; }

    /// <summary>
    /// Resguardo, pueblo indígena y/o comunidad: pertenencia étnica Indígena (Sección 2 D).
    /// </summary>
    public string? NomPuebloResguardo { get; set; }

    /// <summary>
    /// Indicador del estado del registro: 1 = Activo, 0 Inactivo.
    /// </summary>
    public bool IndActivo { get; set; }

    /// <summary>
    /// Fecha de creaci?n del registro, generada autom?ticamente por el sistema.
    /// </summary>
    public DateTime FecCrea { get; set; }

    /// <summary>
    /// FK. Parametro que referencia al usuario que cre? el registro.
    /// </summary>
    public long UsrCrea { get; set; }

    /// <summary>
    /// Fecha de modificacion del registro, generada autom?ticamente por el sistema.
    /// </summary>
    public DateTime? FecModifica { get; set; }

    /// <summary>
    /// FK. Parametro que referencia al usuario que modific? el registro.
    /// </summary>
    public long? UsrModifica { get; set; }

    /// <summary>
    /// Sección 2 E, campo actividadOtra: "Actividad - ¿Cuál?" cuando la actividad es Otros (231).
    /// </summary>
    public string? DescActividadOtra { get; set; }

    /// <summary>
    /// Sección 2 E, campo rolOtro: "Rol - ¿Cuál?" cuando el rol en la comunidad es Otro (241).
    /// </summary>
    public string? DescRolOtro { get; set; }

    /// <summary>
    /// Nombre identitario declarado (Sección 1 C o Sección 2 A). Opcional.
    /// </summary>
    public string? NomIdentitario { get; set; }

    public virtual PersonaAfectada IdPersonaAfectadaNavigation { get; set; } = null!;

    public virtual ICollection<CaractDiscapacidad> CaractDiscapacidades { get; set; } = new List<CaractDiscapacidad>();

    public virtual ICollection<CaractActividadLabor> CaractActividadesLabor { get; set; } = new List<CaractActividadLabor>();

    public virtual ICollection<CaractRolComunidad> CaractRolesComunidad { get; set; } = new List<CaractRolComunidad>();
}
