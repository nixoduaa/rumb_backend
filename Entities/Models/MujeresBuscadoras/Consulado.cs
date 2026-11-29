namespace Entities.Models.MujeresBuscadoras;

/// <summary>
/// Consulado de Colombia en el exterior (RUMB.CONSULADO), solo lectura. Tiene la misma forma que las
/// entidades de Transversal y es la entidad que atiende del Lugar de la Solicitud cuando el país no es Colombia.
/// </summary>
public partial class Consulado
{
    /// <summary>
    /// Identificador único del consulado (columna ID_CONSULADO). Coincide con el Id de la entidad en Transversal.
    /// </summary>
    public long Id { get; set; }

    /// <summary>
    /// Nombre que se muestra en el formulario, por ejemplo Consulado en Quito (Ecuador).
    /// </summary>
    public string Nombre { get; set; } = null!;

    /// <summary>
    /// Abreviatura de la entidad: CONSULADO.
    /// </summary>
    public string? Abrev { get; set; }

    /// <summary>
    /// Tipo de entidad de Transversal: 4 = Consulado.
    /// </summary>
    public long IdTipoEntidad { get; set; }

    /// <summary>
    /// Ciudad del consulado: IdCiudad del catálogo de ciudades de Transversal.
    /// </summary>
    public long IdCiudad { get; set; }

    /// <summary>
    /// Sector estatal de la entidad. Sin uso en los consulados.
    /// </summary>
    public long? IdSectorEstatal { get; set; }

    /// <summary>
    /// Indicador del estado del registro: 1 = Activo, 0 = Inactivo.
    /// </summary>
    public bool IndActivo { get; set; }
}
