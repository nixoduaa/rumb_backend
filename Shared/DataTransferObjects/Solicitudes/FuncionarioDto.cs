namespace Shared.DataTransferObjects.Solicitudes
{
    /// <summary>
    /// Funcionario que tomó la solicitud (Sección 7 D.2). Tabla RUMB.FUNCIONARIO.
    /// </summary>
    public record FuncionarioDto
    {
        public long? IdFuncionario { get; init; }

        /// <summary>
        /// Tipo de documento (catálogo de Transversal, padre 1).
        /// </summary>
        public long IdTipoDoc { get; init; }

        public string NumDoc { get; init; } = string.Empty;

        public string NombresApellidos { get; init; } = string.Empty;
    }
}
