namespace Entities.Models.MujeresBuscadoras;

/// <summary>
/// Tabla RUMB.SOLICITUD_BORRADOR: respuestas actuales de una solicitud que aún no se ha transmitido.
/// </summary>
public partial class SolicitudBorrador
{
    public long IdBorrador { get; set; }

    /// <summary>
    /// Documento JSON en UTF-8 con las respuestas del formulario.
    /// </summary>
    public byte[] DatosJson { get; set; } = null!;

    /// <summary>
    /// Versión del registro. Aumenta con cada edición y evita que dos pestañas se sobrescriban.
    /// </summary>
    public int VersionFila { get; set; }

    public string? NumDocumento { get; set; }

    public string? NombreSolicitante { get; set; }

    /// <summary>
    /// Nombre en mayúsculas y sin tildes, para filtrar la bandeja.
    /// </summary>
    public string? NombreBusqueda { get; set; }

    /// <summary>
    /// Fecha en la que el borrador se elimina automáticamente.
    /// </summary>
    public DateTime FecVence { get; set; }

    /// <summary>
    /// Vivanto ID del funcionario que creó el borrador.
    /// </summary>
    public long UsrCrea { get; set; }

    public DateTime FecCrea { get; set; }

    /// <summary>
    /// Vivanto ID del funcionario que realizó la última edición.
    /// </summary>
    public long? UsrModifica { get; set; }

    public DateTime? FecModifica { get; set; }

    public virtual ICollection<SolicitudBorradorArchivo> Archivos { get; set; } = new List<SolicitudBorradorArchivo>();
}
