namespace Shared.Transversal
{
    /// <summary>
    /// Ids de catálogo (COMPONENTES_VIVANTO.DIST_CATALOGO) que usa la transmisión de solicitudes
    /// (sección "ParametrosRumb" de appsettings). Los valores por defecto son los de Transversal de pruebas.
    /// </summary>
    public class ParametrosRumb
    {
        public const string Seccion = "ParametrosRumb";

        /// <summary>Estado "Trasmitida" (catálogo 308).</summary>
        public long IdEstadoTransmitida { get; set; } = 310;

        /// <summary>Estado "Sin valorador" (catálogo 313, Valoración y Devoluciones): se registra en paralelo al transmitir.</summary>
        public long IdEstadoSinValorador { get; set; } = 314;

        /// <summary>Estados de la solicitud (catálogo 308): Borrador, Trasmitida, Devuelta y Pendiente Trasmitir.</summary>
        public long[] EstadosSolicitud { get; set; } = [309, 310, 311, 312];

        /// <summary>Estados de Valoración y Devoluciones (catálogo 313).</summary>
        public long[] EstadosValoracion { get; set; } = [314, 315, 316, 317, 318];

        /// <summary>Rol "Declarante" (catálogo 343): la solicitante.</summary>
        public long IdRolDeclarante { get; set; } = 344;

        /// <summary>Rol "Funcionario" (catálogo 343): firma sin fila de persona.</summary>
        public long IdRolFuncionario { get; set; } = 347;

        public long RespuestaSi { get; set; } = 361;
        public long RespuestaNo { get; set; } = 362;
        public long RespuestaNsNr { get; set; } = 370;

        /// <summary>"Otras. ¿Cuáles?" (catálogo 371): preguntas que son solo texto.</summary>
        public long RespuestaSoloTexto { get; set; } = 372;

        /// <summary>Sí, No y Parcialmente (catálogo 282).</summary>
        public long[] RespuestasTernarias { get; set; } = [283, 284, 285];

        /// <summary>Siempre, Frecuentemente, A veces y Nunca (catálogo 286).</summary>
        public long[] EscalaFrecuencia { get; set; } = [287, 288, 289, 290];

        /// <summary>Tipos de solicitud admitidos (catálogo 356).</summary>
        public long[] TiposSolicitud { get; set; } = [357, 358];

        /// <summary>Roles de persona admitidos (catálogo 343).</summary>
        public long[] RolesPersona { get; set; } = [344, 345, 346, 347, 348, 349, 350, 359];

        /// <summary>Tipos de firma admitidos (catálogo 351).</summary>
        public long[] TiposFirma { get; set; } = [352, 353, 354, 355];

        /// <summary>Tipo de documento "Sin documento" (catálogo de Transversal, padre 1): esa persona no se busca en MI_PERSONAS.</summary>
        public long IdTipoSinDocumento { get; set; } = 8;

        /// <summary>
        /// Tipo de documento del funcionario de la Sección 7 D.2 (cédula de ciudadanía, padre 1): el formulario solo admite
        /// ese tipo. Se usa en RUMB.FUNCIONARIO y para buscarlo o crearlo en MI_PERSONAS.
        /// </summary>
        public long IdTipoDocumentoFuncionario { get; set; } = 3;

        /// <summary>
        /// Secuencia del PER_ID de MI_PERSONAS (p. ej. "RUV_TRANSVERSALES.SEQ_X") para crear las personas que no están en el
        /// maestro. Vacía: el PER_ID lo asigna la base (trigger).
        /// </summary>
        public string? SecuenciaPerId { get; set; }

        /// <summary>Tamaño máximo de cada archivo transmitido.</summary>
        public int TamanoMaximoArchivoBytes { get; set; } = 5 * 1024 * 1024;

        /// <summary>Cantidad máxima de archivos por solicitud.</summary>
        public int MaximoArchivos { get; set; } = 60;
    }
}
