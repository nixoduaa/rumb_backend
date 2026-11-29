namespace Entities.Models.MujeresBuscadoras;

/// <summary>
/// Tabla RUMB.ESTADO_ACTUAL.
/// </summary>
public partial class EstadoActual
{
    public long IdEstadoActual { get; set; }

    public long IdPersonaAfectada { get; set; }

    public long IdPregunta { get; set; }

    /// <summary>
    /// Sección 3 B: id DIST_CATALOGO de la respuesta, 361 Sí o 362 No (catálogo 360). Obligatorio.
    /// </summary>
    public long IndRespuesta { get; set; }

    public bool IndActivo { get; set; }

    public DateTime FecCrea { get; set; }

    public long UsrCrea { get; set; }

    public DateTime? FecModifica { get; set; }

    public long? UsrModifica { get; set; }

    public virtual PersonaAfectada IdPersonaAfectadaNavigation { get; set; } = null!;

    public virtual Pregunta IdPreguntaNavigation { get; set; } = null!;
}
