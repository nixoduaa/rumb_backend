namespace Entities.Models.MujeresBuscadoras;

/// <summary>
/// Tabla RUMB.LUGAR_OCURRENCIA.
/// </summary>
public partial class LugarOcurrencia
{
    public long IdLugarOcurre { get; set; }

    public long IdPersonaAfectada { get; set; }

    public long? IdTipoTerritorio { get; set; }

    /// <summary>
    /// Sección 3 C, campo paisFronterizo: país en zona fronteriza. Vacío en territorio nacional (Colombia). Opcional.
    /// </summary>
    public long? IdPaisDesaparece { get; set; }

    public long? IdDptoDesaparece { get; set; }

    public long? IdMpioCiudadDesaparece { get; set; }

    public bool IndActivo { get; set; }

    public DateTime FecCrea { get; set; }

    public long UsrCrea { get; set; }

    public DateTime? FecModifica { get; set; }

    public long? UsrModifica { get; set; }

    public virtual PersonaAfectada IdPersonaAfectadaNavigation { get; set; } = null!;
}
