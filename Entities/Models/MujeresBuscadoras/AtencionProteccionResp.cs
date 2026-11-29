namespace Entities.Models.MujeresBuscadoras;

/// <summary>
/// Tabla RUMB.ATENCION_PROTECCION_RESP.
/// </summary>
public partial class AtencionProteccionResp
{
    public long IdAtencionProteccion { get; set; }

    public long IdHechoDeclarado { get; set; }

    /// <summary>
    /// Anexos D, campo solicitoProteccion: 1 = Sí, 0 = No. Obligatorio.
    /// </summary>
    public bool IndSolicitoAtencion { get; set; }

    /// <summary>
    /// Anexos D, campo entidadProteccion: entidad a la que pidió atención o protección.
    /// </summary>
    public string? NomEntidad { get; set; }

    /// <summary>
    /// Anexos D, campo recibioProteccion: 1 = Sí, 0 = No. Obligatorio.
    /// </summary>
    public bool IndRecibioAtencion { get; set; }

    /// <summary>
    /// Anexos D, campo tipoProteccion: atención o medida de protección recibida.
    /// </summary>
    public string? DescTipoAtencion { get; set; }

    public bool IndActivo { get; set; }

    public DateTime FecCrea { get; set; }

    public long UsrCrea { get; set; }

    public DateTime? FecModifica { get; set; }

    public long? UsrModifica { get; set; }
}
