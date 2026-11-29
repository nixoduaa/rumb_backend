namespace Entities.Models.MujeresBuscadoras;

/// <summary>
/// Tabla RUMB.ESTADO_SOLICITUD.
/// </summary>
public partial class EstadoSolicitud
{
    public long IdEstadoSolicitud { get; set; }

    public long IdSolicitud { get; set; }

    public long IdEstado { get; set; }

    public DateTime FecEstado { get; set; }

    public bool IndActivo { get; set; }

    public DateTime FecCrea { get; set; }

    public long UsrCrea { get; set; }

    public DateTime? FecModifica { get; set; }

    public long? UsrModifica { get; set; }

    public virtual Solicitud IdSolicitudNavigation { get; set; } = null!;
}
