namespace Entities.Models.MujeresBuscadoras;

/// <summary>
/// Tabla RUMB.SOLICITUD_BORRADOR_ARCHIVO: firmas, huellas y documentos soporte de un borrador.
/// </summary>
public partial class SolicitudBorradorArchivo
{
    public long IdArchivo { get; set; }

    public long IdBorrador { get; set; }

    /// <summary>
    /// Campo del formulario al que pertenece el archivo, por ejemplo firmaSolicitante.
    /// </summary>
    public string Campo { get; set; } = null!;

    public string NombreArchivo { get; set; } = null!;

    public string TipoContenido { get; set; } = null!;

    public int TamanoBytes { get; set; }

    public byte[] Contenido { get; set; } = null!;

    /// <summary>
    /// Vivanto ID del funcionario que cargó el archivo.
    /// </summary>
    public long UsrCrea { get; set; }

    public DateTime FecCrea { get; set; }

    public virtual SolicitudBorrador IdBorradorNavigation { get; set; } = null!;
}
