namespace Entities.Models.MujeresBuscadoras;

/// <summary>
/// Tabla RUMB.DEVOLUCION_SOLICITUD.
/// </summary>
public partial class DevolucionSolicitud
{
    public long IdDevolucion { get; set; }

    public long IdValoracion { get; set; }

    public int NumDevolucion { get; set; }

    public DateTime FecDevolucion { get; set; }

    /// <summary>
    /// Indica el estado del registro. Se inicializa con valor 1 (Activo). Valores permitidos: 1=Activo, 0=Inactivo.
    /// </summary>
    public bool IndActivo { get; set; }

    public DateTime FecCrea { get; set; }

    public long UsrCrea { get; set; }

    public DateTime? FecModifica { get; set; }

    public long? UsrModifica { get; set; }

    public virtual ValoracionSolicitud IdValoracionNavigation { get; set; } = null!;

    public virtual ICollection<DetalleDevolucion> DetalleDevoluciones { get; set; } = new List<DetalleDevolucion>();
}
