namespace Shared.DataTransferObjects.Solicitudes
{
    /// <summary>
    /// Datos de contacto de una persona. El tipo es el rol: 344 principal, 348 alterno o el rol del apoyo. Tabla RUMB.DATOS_CONTACTO.
    /// </summary>
    public record DatosContactoDto
    {
        public long PerId { get; init; }

        public long? IdTipoContacto { get; init; }

        public long? IdPaisContacto { get; init; }

        public long? IdDptoContacto { get; init; }

        public long? IdMpioContacto { get; init; }

        public string? BarrioContacto { get; init; }

        public string? VeredaContacto { get; init; }

        public string? LocalidadContacto { get; init; }

        public string? DireccionContacto { get; init; }

        public string? Fijo { get; init; }

        public string? Celular { get; init; }

        public string? CorreoElectronico { get; init; }
    }
}
