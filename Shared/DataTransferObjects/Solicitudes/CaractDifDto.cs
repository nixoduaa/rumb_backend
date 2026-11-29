namespace Shared.DataTransferObjects.Solicitudes
{
    /// <summary>
    /// Caracterización con enfoque diferencial de una persona. Tabla RUMB.CARACT_DIF.
    /// </summary>
    public record CaractDifDto
    {
        public int NumConsecPersona { get; init; }

        public long IdRelacionPersona { get; init; }

        public long IdSexo { get; init; }

        public long IdOrientacionSexual { get; init; }

        public long IdIdentidadGenero { get; init; }

        public bool IndCampesino { get; init; }

        public bool IndCabezaFamilia { get; init; }

        public bool IndGestanteLactante { get; init; }

        public string? DescActividadOtra { get; init; }

        public bool? IndPersonaCuidadora { get; init; }

        public string? DescRolOtro { get; init; }

        public long? IdRegimenEsp { get; init; }

        public bool IndPersonaDesaparecida { get; init; }

        public long IdPertenenciaEtnica { get; init; }

        public string? NomConseOrganiComuni { get; init; }

        public string? NomKumpaniaVitsa { get; init; }

        public string? NomPuebloResguardo { get; init; }

        public string? NomIdentitario { get; init; }

        public IEnumerable<CaractDiscapacidadDto> CaractDiscapacidades { get; init; } = [];

        public IEnumerable<CaractActividadLaborDto> CaractActividadesLabor { get; init; } = [];

        public IEnumerable<CaractRolComunidadDto> CaractRolesComunidad { get; init; } = [];
    }
}
