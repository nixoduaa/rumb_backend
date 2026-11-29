namespace Entities.Models.MujeresBuscadoras;

/// <summary>
/// Tabla RUMB.VALORACION_SOLICITUD.
/// </summary>
public partial class ValoracionSolicitud
{
    public long IdValoracion { get; set; }

    public long IdSolicitud { get; set; }

    /// <summary>
    /// FK. Almacena el ID del Valorador o del Analista
    /// </summary>
    public long? IdGestorSolicitud { get; set; }

    public DateTime? FecInicio { get; set; }

    public DateTime? FecVence { get; set; }

    public bool IndActivo { get; set; }

    public DateTime FecCrea { get; set; }

    public long UsrCrea { get; set; }

    public DateTime? FecModifica { get; set; }

    public long? UsrModifica { get; set; }

    public virtual Solicitud IdSolicitudNavigation { get; set; } = null!;

    public virtual ICollection<DevolucionSolicitud> DevolucionSolicitudes { get; set; } = new List<DevolucionSolicitud>();

    public virtual ICollection<ObservacionValoracion> ObservacionValoraciones { get; set; } = new List<ObservacionValoracion>();
}
