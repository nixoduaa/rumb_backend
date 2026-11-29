namespace Entities.Models.MujeresBuscadoras;

/// <summary>
/// Tabla RUMB.OBSERVACION_VALORACION.
/// </summary>
public partial class ObservacionValoracion
{
    public long IdObservacion { get; set; }

    public long IdValoracion { get; set; }

    /// <summary>
    /// Identifica el tipo de observación registrada durante la valoración.
    /// </summary>
    public long IdTipoObs { get; set; }

    /// <summary>
    /// Texto de la observación registrada por el funcionario responsable del proceso de valoración.
    /// </summary>
    public string ObsValoracion { get; set; } = null!;

    public bool IndActivo { get; set; }

    public DateTime FecCrea { get; set; }

    public long UsrCrea { get; set; }

    public DateTime? FecModifica { get; set; }

    public long? UsrModifica { get; set; }

    public virtual ValoracionSolicitud IdValoracionNavigation { get; set; } = null!;
}
