namespace Entities.Models.MujeresBuscadoras;

/// <summary>
/// Tabla RUMB.VIOLENCIA_SOBREVINIENTE.
/// </summary>
public partial class ViolenciaSobreviniente
{
    public long IdViolenciaSobreviniente { get; set; }

    public long IdPersonaAfectada { get; set; }

    public string? NomEntidadAcudio { get; set; }

    public string? NomPersonaAgresora { get; set; }

    public bool IndActivo { get; set; }

    public DateTime FecCrea { get; set; }

    public long UsrCrea { get; set; }

    public DateTime? FecModifica { get; set; }

    public long? UsrModifica { get; set; }

    public virtual PersonaAfectada IdPersonaAfectadaNavigation { get; set; } = null!;

    public virtual ICollection<ViolenciaSobrevinienteResp> ViolenciaSobrevinienteResps { get; set; } = new List<ViolenciaSobrevinienteResp>();
}
