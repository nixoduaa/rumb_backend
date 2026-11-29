namespace Entities.Models.MujeresBuscadoras;

/// <summary>
/// Persona del maestro de personas del RUV (RUV_TRANSVERSALES.MI_PERSONAS).
/// RUMB usa únicamente estos campos, según lo acordado con el equipo de desarrollo (2026-11-20).
/// Al transmitir, la persona que no está en el maestro se crea con estos mismos campos (2026-11-26).
/// </summary>
public partial class MiPersona
{
    /// <summary>
    /// Código único asignado al registro de persona, generado por secuencia.
    /// </summary>
    public long PerId { get; set; }

    /// <summary>
    /// Tipo de documento de identidad. Los códigos 2 a 8 coinciden con el catálogo de Transversal, padre 1.
    /// </summary>
    public long? PerTipodoc { get; set; }

    /// <summary>
    /// Número de documento de identidad.
    /// </summary>
    public string? PerDocumento { get; set; }

    /// <summary>
    /// Primer nombre.
    /// </summary>
    public string? PerNombre1 { get; set; }

    /// <summary>
    /// Segundo nombre.
    /// </summary>
    public string? PerNombre2 { get; set; }

    /// <summary>
    /// Primer apellido.
    /// </summary>
    public string? PerApellido1 { get; set; }

    /// <summary>
    /// Segundo apellido.
    /// </summary>
    public string? PerApellido2 { get; set; }

    /// <summary>
    /// Fecha de nacimiento.
    /// </summary>
    public DateTime? PerFchNacimiento { get; set; }
}
