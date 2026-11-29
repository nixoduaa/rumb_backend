namespace Entities.Models.MujeresBuscadoras;

/// <summary>
/// Tabla RUMB.DOCUMENTO_APORTADO.
/// </summary>
public partial class DocumentoAportado
{
    public long IdDocumentoAportado { get; set; }

    public long IdSolicitud { get; set; }

    /// <summary>
    /// Identificador ?nico del documento almacenado en Archivu correspondiente a la evidencia de autenticaci?n.
    /// </summary>
    public string? IdDocumentoArchidu { get; set; }

    public string? UrlDocumento { get; set; }

    /// <summary>
    /// Nombre del documento
    /// </summary>
    public string? NomDocumento { get; set; }

    /// <summary>
    /// Tamaño del archivo en bytes. Es la práctica más común porque permite convertir posteriormente a KB, MB o GB según se requiera.
    /// </summary>
    public long? TamanoDocumento { get; set; }

    /// <summary>
    /// Tipo o extensión del documento (PDF, PNG, JPG, JPEG, TIFF, etc.). Se parametrizan en la tabla catalogo
    /// </summary>
    public long? IdTipoDocumento { get; set; }

    public bool IndActivo { get; set; }

    public DateTime FecCrea { get; set; }

    public long UsrCrea { get; set; }

    public DateTime? FecModifica { get; set; }

    public long? UsrModifica { get; set; }

    /// <summary>
    /// Tipo MIME del soporte.
    /// </summary>
    public string? TipoContenido { get; set; }

    public virtual Solicitud IdSolicitudNavigation { get; set; } = null!;
}
