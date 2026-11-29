namespace Entities.Models.MujeresBuscadoras;

/// <summary>
/// Tabla RUMB.CARACT_ACTIVIDAD_LABOR: una fila por actividad, labor u oficio de la persona (Sección 2 E).
/// </summary>
public partial class CaractActividadLabor
{
    public long IdCaractActividadLabor { get; set; }

    public long IdCaractDif { get; set; }

    /// <summary>
    /// Id DIST_CATALOGO del padre 209.
    /// </summary>
    public long IdActividadLabor { get; set; }

    public bool IndActivo { get; set; }

    public DateTime FecCrea { get; set; }

    public long UsrCrea { get; set; }

    public DateTime? FecModifica { get; set; }

    public long? UsrModifica { get; set; }

    public virtual CaractDif IdCaractDifNavigation { get; set; } = null!;
}
