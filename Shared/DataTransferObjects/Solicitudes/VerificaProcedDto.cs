namespace Shared.DataTransferObjects.Solicitudes
{
    /// <summary>
    /// Verificación del procedimiento y datos del funcionario (Sección 7). Tabla RUMB.VERIFICA_PROCED.
    /// </summary>
    public record VerificaProcedDto
    {
        public bool? IndEnmendarCorreg { get; init; }

        public string? DescEnmendarCorrige { get; init; }

        public bool IndAgregaComplement { get; init; }

        public string? DescAgregaComplement { get; init; }

        public int? CntDocsAportados { get; init; }

        public int? CntSoportes { get; init; }

        public string? DescSoportes { get; init; }

        public int? CntTotalFolios { get; init; }

        public bool? IndLeyoSolicitud { get; init; }

        public bool? IndIncluyoCorrec { get; init; }

        public bool? IndOrientaTramite { get; init; }

        public bool? IndDeclSabeFirmar { get; init; }

        public string? CargoFuncionario { get; init; }
    }
}
