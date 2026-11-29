namespace Entities.Models.MujeresBuscadoras;

/// <summary>
/// Tabla RUMB.VIOLENCIA_SOBREVINIENTE_RESP.
/// </summary>
public partial class ViolenciaSobrevinienteResp
{
    public long IdViolenciaSobrevinienteResp { get; set; }

    public long IdViolenciaSobreviniente { get; set; }

    public long IdPregunta { get; set; }

    /// <summary>
    /// Sección 5 B: 361 Sí, 362 No o 370 No sabe / No responde (catálogo 360). Sección 5 C: 361 o 362. Obligatorio.
    /// </summary>
    public long IndRespuesta { get; set; }

    public string? DescRespuesta { get; set; }

    public bool IndActivo { get; set; }

    public DateTime FecCrea { get; set; }

    public long UsrCrea { get; set; }

    public DateTime? FecModifica { get; set; }

    public long? UsrModifica { get; set; }

    public virtual Pregunta IdPreguntaNavigation { get; set; } = null!;

    public virtual ViolenciaSobreviniente IdViolenciaSobrevinienteNavigation { get; set; } = null!;
}
