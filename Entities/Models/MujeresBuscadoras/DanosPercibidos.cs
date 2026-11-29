namespace Entities.Models.MujeresBuscadoras;

/// <summary>
/// Tabla RUMB.DANOS_PERCIBIDOS.
/// </summary>
public partial class DanosPercibidos
{
    public long IdDanosPercibidos { get; set; }

    public long IdPersonaAfectada { get; set; }

    public long IdPregunta { get; set; }

    /// <summary>
    /// Sección 5 D: 287 Siempre, 288 Frecuentemente, 289 A veces o 290 Nunca (catálogo 286). En las preguntas que son solo texto lleva 372 (Otras. ¿Cuáles?, catálogo 371) y el texto va en DESC_RESPUESTA. Caso: Otro - ¿Cuál? (144, 174, 178, 180 y 185). Obligatorio.
    /// </summary>
    public long IndRespuesta { get; set; }

    public string? DescRespuesta { get; set; }

    public bool IndActivo { get; set; }

    public DateTime FecCrea { get; set; }

    public long UsrCrea { get; set; }

    public DateTime? FecModifica { get; set; }

    public long? UsrModifica { get; set; }

    public virtual PersonaAfectada IdPersonaAfectadaNavigation { get; set; } = null!;

    public virtual Pregunta IdPreguntaNavigation { get; set; } = null!;
}
