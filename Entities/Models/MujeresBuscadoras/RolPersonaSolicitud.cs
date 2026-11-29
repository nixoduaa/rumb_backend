namespace Entities.Models.MujeresBuscadoras;

/// <summary>
/// Tabla RUMB.ROL_PERSONA_SOLICITUD.
/// </summary>
public partial class RolPersonaSolicitud
{
    public long IdPersonaSolicitud { get; set; }

    public long IdSolicitud { get; set; }

    public long PerId { get; set; }

    public long IdRolPersona { get; set; }

    public bool IndActivo { get; set; }

    public DateTime FecCrea { get; set; }

    public long UsrCrea { get; set; }

    public DateTime? FecModifica { get; set; }

    public long? UsrModifica { get; set; }

    public virtual Solicitud IdSolicitudNavigation { get; set; } = null!;

    public virtual ICollection<AutenticacionSolicitud> AutenticacionSolicitudes { get; set; } = new List<AutenticacionSolicitud>();
}
