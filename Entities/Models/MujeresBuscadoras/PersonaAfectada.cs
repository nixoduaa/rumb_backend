namespace Entities.Models.MujeresBuscadoras;

/// <summary>
/// Tabla RUMB.PERSONA_AFECTADA.
/// </summary>
public partial class PersonaAfectada
{
    public long IdPersonaAfectada { get; set; }

    public long PerId { get; set; }

    public long IdSolicitud { get; set; }

    public bool IndActivo { get; set; }

    public DateTime FecCrea { get; set; }

    public long UsrCrea { get; set; }

    public DateTime? FecModifica { get; set; }

    public long? UsrModifica { get; set; }

    /// <summary>
    /// País de nacionalidad declarado (id de país de Transversal).
    /// </summary>
    public long? IdPaisNacionalidad { get; set; }

    public virtual Solicitud IdSolicitudNavigation { get; set; } = null!;

    public virtual CaractDif? CaractDif { get; set; }

    public virtual ICollection<DanosPercibidos> DanosPercibidos { get; set; } = new List<DanosPercibidos>();

    public virtual ICollection<EstadoActual> EstadoActuales { get; set; } = new List<EstadoActual>();


    public virtual LaboresBusqueda? LaboresBusqueda { get; set; }

    public virtual LugarOcurrencia? LugarOcurrencia { get; set; }

    public virtual ViolenciaSobreviniente? ViolenciaSobreviniente { get; set; }
}
