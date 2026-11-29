namespace Entities.Models.MujeresBuscadoras;

/// <summary>
/// Tabla RUMB.VERIFICA_PROCED.
/// </summary>
public partial class VerificaProced
{
    public long IdVerifica { get; set; }

    public long IdSolicitud { get; set; }

    public bool? IndEnmendarCorreg { get; set; }

    public string? DescEnmendarCorrige { get; set; }

    public bool IndAgregaComplement { get; set; }

    public string? DescAgregaComplement { get; set; }

    public int? CntDocsAportados { get; set; }

    public int? CntSoportes { get; set; }

    public string? DescSoportes { get; set; }

    public int? CntTotalFolios { get; set; }

    /// <summary>
    /// Sección 7 D.2, campo funcionarioCargo: cargo del funcionario. Obligatorio en el formulario.
    /// </summary>
    public string? CargoFuncionario { get; set; }

    public bool? IndLeyoSolicitud { get; set; }

    public bool? IndIncluyoCorrec { get; set; }

    public bool? IndOrientaTramite { get; set; }

    public bool? IndDeclSabeFirmar { get; set; }

    public bool IndActivo { get; set; }

    public DateTime FecCrea { get; set; }

    public long UsrCrea { get; set; }

    public DateTime? FecModifica { get; set; }

    public long? UsrModifica { get; set; }

    public virtual Solicitud IdSolicitudNavigation { get; set; } = null!;
}
