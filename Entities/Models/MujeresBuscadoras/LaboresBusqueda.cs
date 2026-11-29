namespace Entities.Models.MujeresBuscadoras;

/// <summary>
/// Tabla RUMB.LABORES_BUSQUEDA.
/// </summary>
public partial class LaboresBusqueda
{
    public long IdLaboresBusqueda { get; set; }

    public long IdPersonaAfectada { get; set; }

    public DateTime? FecInicioBusqueda { get; set; }

    public long? IdPaisInicio { get; set; }

    public long? IdDptoInicio { get; set; }

    public long? IdMpioInicio { get; set; }

    public bool? IndPerteneceOrganizacion { get; set; }

    public string? NomOrganizacionPertenece { get; set; }

    public bool? IndAcompanadaBusqueda { get; set; }

    public string? NomOrganizacionAcompana { get; set; }

    /// <summary>
    /// Sección 4 A, campo continuaBusqueda: 1 = continúa con labores de búsqueda, 0 = no. Obligatorio.
    /// </summary>
    public bool IndContinuaBusqueda { get; set; }

    /// <summary>
    /// Indicador del estado del registro: 1 = Activo, 0 = Inactivo.
    /// </summary>
    public bool IndActivo { get; set; }

    /// <summary>
    /// Fecha de creación del registro.
    /// </summary>
    public DateTime FecCrea { get; set; }

    /// <summary>
    /// Vivanto ID del funcionario que creó el registro.
    /// </summary>
    public long UsrCrea { get; set; }

    /// <summary>
    /// Fecha de la última modificación del registro.
    /// </summary>
    public DateTime? FecModifica { get; set; }

    /// <summary>
    /// Vivanto ID del funcionario que modificó el registro.
    /// </summary>
    public long? UsrModifica { get; set; }

    public virtual PersonaAfectada IdPersonaAfectadaNavigation { get; set; } = null!;

    public virtual ICollection<LaboresBusquedaResp> LaboresBusquedaResps { get; set; } = new List<LaboresBusquedaResp>();
}
