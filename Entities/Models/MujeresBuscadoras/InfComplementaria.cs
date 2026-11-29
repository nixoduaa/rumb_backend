namespace Entities.Models.MujeresBuscadoras;

/// <summary>
/// Tabla RUMB.INF_COMPLEMENTARIA.
/// </summary>
public partial class InfComplementaria
{
    public long IdInfComplement { get; set; }

    public long IdSolicitud { get; set; }

    public string? DescComplementaria { get; set; }

    public bool IndActivo { get; set; }

    public DateTime FecCrea { get; set; }

    public long UsrCrea { get; set; }

    public DateTime? FecModifica { get; set; }

    public long? UsrModifica { get; set; }

    public virtual Solicitud IdSolicitudNavigation { get; set; } = null!;
}
