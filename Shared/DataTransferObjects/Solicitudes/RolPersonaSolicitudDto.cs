namespace Shared.DataTransferObjects.Solicitudes
{
    /// <summary>
    /// Rol de una persona en la solicitud (catálogo 343 de Transversal). Tabla RUMB.ROL_PERSONA_SOLICITUD.
    /// </summary>
    public record RolPersonaSolicitudDto
    {
        public long IdPersonaSolicitud { get; init; }

        public long PerId { get; init; }

        public long IdRolPersona { get; init; }
    }
}
