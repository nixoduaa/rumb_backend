namespace Entities.Models.MujeresBuscadoras;

/// <summary>
/// Tabla RUMB.PREGUNTA.
/// </summary>
public partial class Pregunta
{
    /// <summary>
    /// Identificador único de la entidad PREGUNTA, generado automáticamente por Oracle de forma incremental al crear el registro.
    /// </summary>
    public long IdPregunta { get; set; }

    /// <summary>
    /// Nombre de la sección del formulario (por ejemplo, Sección 4: Labores de Búsqueda). Solo en las filas de bloque (NIVEL = 0).
    /// </summary>
    public string? Seccion { get; set; }

    /// <summary>
    /// Nombre del bloque dentro de la sección. Solo en las filas de bloque (NIVEL = 0).
    /// </summary>
    public string? Bloque { get; set; }

    /// <summary>
    /// Marca del bloque o subbloque como se muestra en el formulario (A, B, D.1). Solo en títulos y subtítulos; nulo en las preguntas.
    /// </summary>
    public string? Prefijo { get; set; }

    /// <summary>
    /// Texto de la pregunta, sin prefijo. En los subbloques es su título.
    /// </summary>
    public string? TextoPregunta { get; set; }

    /// <summary>
    /// Utilidad del dato, tipo de respuesta y condición en que aparece la pregunta.
    /// </summary>
    public string? DescPregunta { get; set; }

    /// <summary>
    /// FK. Parámetro que referencia la entidad PREGUNTA (ID_PREGUNTA) del elemento padre: Permite representar jerarquias entre secciones, bloques y preguntas del formulario. En los bloques se referencia a sí mismo.
    /// </summary>
    public long IdPadre { get; set; }

    /// <summary>
    /// Posición del elemento dentro de su padre. Los bloques tienen 0.
    /// </summary>
    public int Orden { get; set; }

    /// <summary>
    /// Indicador del estado del registro: 1 = Activo, 0 = Inactivo.
    /// </summary>
    public bool IndActivo { get; set; }

    /// <summary>
    /// Fecha de creación del registro, generada automáticamente por el sistema.
    /// </summary>
    public DateTime FecCrea { get; set; }

    /// <summary>
    /// FK. Parámetro que referencia al usuario que creó el registro.
    /// </summary>
    public long UsrCrea { get; set; }

    /// <summary>
    /// Fecha de modificación del registro.
    /// </summary>
    public DateTime? FecModifica { get; set; }

    /// <summary>
    /// FK. Parámetro que referencia al usuario que modificó el registro.
    /// </summary>
    public long? UsrModifica { get; set; }

    public virtual ICollection<DanosPercibidos> DanosPercibidos { get; set; } = new List<DanosPercibidos>();

    public virtual ICollection<EstadoActual> EstadoActuales { get; set; } = new List<EstadoActual>();

    public virtual ICollection<LaboresBusquedaResp> LaboresBusquedaResps { get; set; } = new List<LaboresBusquedaResp>();

    public virtual ICollection<ViolenciaSobrevinienteResp> ViolenciaSobrevinienteResps { get; set; } = new List<ViolenciaSobrevinienteResp>();
}
