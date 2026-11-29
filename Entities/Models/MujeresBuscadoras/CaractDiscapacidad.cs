namespace Entities.Models.MujeresBuscadoras;

/// <summary>
/// Tabla RUMB.CARACT_DISCAPACIDAD.
/// </summary>
public partial class CaractDiscapacidad
{
    public long IdCaractDiscapacidad { get; set; }

    public long IdCaractDif { get; set; }

    public long IdDiscapacidad { get; set; }

    public bool IndActivo { get; set; }

    public DateTime FecCrea { get; set; }

    public long UsrCrea { get; set; }

    public DateTime? FecModifica { get; set; }

    public long? UsrModifica { get; set; }

    public virtual CaractDif IdCaractDifNavigation { get; set; } = null!;
}
