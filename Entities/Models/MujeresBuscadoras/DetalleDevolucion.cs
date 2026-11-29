namespace Entities.Models.MujeresBuscadoras;

/// <summary>
/// Tabla RUMB.DETALLE_DEVOLUCION.
/// </summary>
public partial class DetalleDevolucion
{
    public long IdDetalleDevolucion { get; set; }

    public long IdDevolucion { get; set; }

    public long IdRazonDevolucion { get; set; }

    public bool IndActivo { get; set; }

    public DateTime FecCrea { get; set; }

    public long UsrCrea { get; set; }

    public DateTime? FecModifica { get; set; }

    public long? UsrModifica { get; set; }

    public virtual DevolucionSolicitud IdDevolucionNavigation { get; set; } = null!;
}
