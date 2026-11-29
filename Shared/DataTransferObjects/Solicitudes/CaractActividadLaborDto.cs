namespace Shared.DataTransferObjects.Solicitudes
{
    /// <summary>
    /// Actividad, labor u oficio de una persona. Tabla RUMB.CARACT_ACTIVIDAD_LABOR.
    /// </summary>
    public record CaractActividadLaborDto
    {
        public long IdActividadLabor { get; init; }
    }
}
