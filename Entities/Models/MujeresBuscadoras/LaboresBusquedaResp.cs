namespace Entities.Models.MujeresBuscadoras;

/// <summary>
/// Tabla RUMB.LABORES_BUSQUEDA_RESP.
/// </summary>
public partial class LaboresBusquedaResp
{
    public long IdLaboresBusquedaResp { get; set; }

    public long IdLaboresBusqueda { get; set; }

    public long IdPregunta { get; set; }

    /// <summary>
    /// Sección 4 B a G: 361 Sí o 362 No (catálogo 360). Sección 5 A: 283 Sí, 284 No o 285 Parcialmente (catálogo 282). En las preguntas que son solo texto lleva 372 (Otras. ¿Cuáles?, catálogo 371) y el texto va en DESC_RESPUESTA. Caso: pregunta 27. Obligatorio.
    /// </summary>
    public long IndRespuesta { get; set; }

    public string? DescRespuesta { get; set; }

    public bool IndActivo { get; set; }

    public DateTime FecCrea { get; set; }

    public long UsrCrea { get; set; }

    public DateTime? FecModifica { get; set; }

    public long? UsrModifica { get; set; }

    public virtual LaboresBusqueda IdLaboresBusquedaNavigation { get; set; } = null!;

    public virtual Pregunta IdPreguntaNavigation { get; set; } = null!;
}
