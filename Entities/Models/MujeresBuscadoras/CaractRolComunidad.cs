namespace Entities.Models.MujeresBuscadoras;

/// <summary>
/// Tabla RUMB.CARACT_ROL_COMUNIDAD: una fila por rol en la comunidad de la persona (Sección 2 E).
/// </summary>
public partial class CaractRolComunidad
{
    public long IdCaractRolComunidad { get; set; }

    public long IdCaractDif { get; set; }

    /// <summary>
    /// Id DIST_CATALOGO del padre 234.
    /// </summary>
    public long IdRolComunidad { get; set; }

    public bool IndActivo { get; set; }

    public DateTime FecCrea { get; set; }

    public long UsrCrea { get; set; }

    public DateTime? FecModifica { get; set; }

    public long? UsrModifica { get; set; }

    public virtual CaractDif IdCaractDifNavigation { get; set; } = null!;
}
