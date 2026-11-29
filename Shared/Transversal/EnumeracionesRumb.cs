namespace Shared.Transversal
{
    /// <summary>
    /// Enumeraciones del Registro Único de Mujeres Buscadoras (RUMB).
    /// </summary>
    public class EnumeracionesRumb
    {
        /// <summary>
        /// Estados del flujo de una solicitud (ver frontend: utils/rumbEstados.ts).
        /// TODO: alinear los valores con los ids de la tabla paramétrica cuando exista el modelo de datos.
        /// </summary>
        public enum EstadosSolicitud
        {
            Borrador = 1,
            Transmitida = 2,
            PorEvaluar = 3,
            EnDevolucion = 4,
            DevueltoAnalista = 5,
            ActoAdministrativo = 6,
            ReevaluarFuncionario = 7
        }

        public enum ActivoInactivo
        {
            Inactivo = 0,
            Activo = 1
        }
    }
}
