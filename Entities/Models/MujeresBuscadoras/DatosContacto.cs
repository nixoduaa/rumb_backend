namespace Entities.Models.MujeresBuscadoras;

/// <summary>
/// Tabla RUMB.DATOS_CONTACTO.
/// </summary>
public partial class DatosContacto
{
    public long IdContacto { get; set; }

    public long PerId { get; set; }

    public long? IdTipoContacto { get; set; }

    public long? IdPaisContacto { get; set; }

    public long? IdDptoContacto { get; set; }

    public long? IdMpioContacto { get; set; }

    /// <summary>
    /// Sección 1 D y E, campos barrio y altBarrio. La vereda va en VEREDA_CONTACTO.
    /// </summary>
    public string? BarrioContacto { get; set; }

    public string? DireccionContacto { get; set; }

    public string? IndicativoInternacional { get; set; }

    public string? Fijo { get; set; }

    public string? Celular { get; set; }

    public string? CorreoElectronico { get; set; }

    public bool IndActivo { get; set; }

    public DateTime FecCrea { get; set; }

    public long UsrCrea { get; set; }

    public DateTime? FecModifica { get; set; }

    public long? UsrModifica { get; set; }

    /// <summary>
    /// Sección 1 D y E, campos vereda y altVereda; y la vereda del apoyo (bloque F).
    /// </summary>
    public string? VeredaContacto { get; set; }

    /// <summary>
    /// Sección 1 F, campo apoyoLocalidad: localidad del intérprete, representante o apoyo.
    /// </summary>
    public string? LocalidadContacto { get; set; }
}
