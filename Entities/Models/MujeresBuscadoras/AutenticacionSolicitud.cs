namespace Entities.Models.MujeresBuscadoras;

/// <summary>
/// Tabla RUMB.AUTENTICACION_SOLICITUD.
/// </summary>
public partial class AutenticacionSolicitud
{
    /// <summary>
    /// Identificador ?nico de la entidad AUTENTICACION_SOLICITUD, generado autom?ticamente por Oracle de forma incremental al crear el registro.
    /// </summary>
    public long IdAutenticacion { get; set; }

    /// <summary>
    /// FK a ROL_PERSONA_SOLICITUD de quien firma. Vacío en la firma del funcionario, cuyos datos van en VERIFICA_PROCED.
    /// </summary>
    public long? IdPersonaSolicitud { get; set; }

    /// <summary>
    /// Tipo de firma: id DIST_CATALOGO del padre 351 (352 Electrónica, 353 Física, 354 Por foto, 355 Huella).
    /// </summary>
    public long IdTipoAutenticacion { get; set; }

    /// <summary>
    /// Identificador único del documento almacenado en Archivu. Ejemplo  A8F7B9D3E6C2458A
    /// </summary>
    public string? IdDocumentoArchidu { get; set; }

    /// <summary>
    /// URL de ubicaci?n del archivo que contiene la firma y huella f?sica, almacenado en el repositorio.
    /// </summary>
    public string? UrlDocumento { get; set; }

    /// <summary>
    /// Nombre del documento guardado
    /// </summary>
    public string? NomDocumento { get; set; }

    /// <summary>
    /// Tamaño del archivo en bytes. Es la práctica más común porque permite convertir posteriormente a KB, MB o GB según se requiera.
    /// </summary>
    public long? TamanoDocumento { get; set; }

    public long? IdTipoDocumento { get; set; }

    /// <summary>
    /// Indicador del estado del registro: 1 = Activo, 0 Inactivo.
    /// </summary>
    public bool IndActivo { get; set; }

    /// <summary>
    /// Fecha de creaci?n del registro, generada autom?ticamente por el sistema.
    /// </summary>
    public DateTime FecCrea { get; set; }

    /// <summary>
    /// FK. Parametro que referencia al usuario que cre? el registro.
    /// </summary>
    public long UsrCrea { get; set; }

    /// <summary>
    /// Fecha de modificacion del registro, generada autom?ticamente por el sistema.
    /// </summary>
    public DateTime? FecModifica { get; set; }

    /// <summary>
    /// FK. Parametro que referencia al usuario que modific? el registro.
    /// </summary>
    public long? UsrModifica { get; set; }

    /// <summary>
    /// Tipo MIME del archivo de la firma o la huella (image/png, application/pdf).
    /// </summary>
    public string? TipoContenido { get; set; }

    /// <summary>
    /// Fila de ROL_PERSONA_SOLICITUD de quien firma: de ella salen la solicitud y el rol del firmante.
    /// </summary>
    public virtual RolPersonaSolicitud? IdPersonaSolicitudNavigation { get; set; }
}
