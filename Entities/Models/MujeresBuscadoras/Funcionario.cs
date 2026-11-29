namespace Entities.Models.MujeresBuscadoras;

/// <summary>
/// Funcionario que toma las solicitudes (RUMB.FUNCIONARIO). Se registra o se actualiza al transmitir, con los datos
/// de la Sección 7 D.2. Un funcionario es único por tipo y número de documento.
/// </summary>
public partial class Funcionario
{
    public long IdFuncionario { get; set; }

    /// <summary>
    /// Vivanto ID del usuario que registró al funcionario por primera vez (ADMINUSUARIOSVIVANTO.USUARIO.IDUSUARIO).
    /// </summary>
    public long IdVivanto { get; set; }

    /// <summary>
    /// Tipo de documento (catálogo de Transversal, padre 1). El formulario solo admite cédula de ciudadanía.
    /// </summary>
    public long IdTipoDoc { get; set; }

    public string NumDoc { get; set; } = null!;

    /// <summary>
    /// Sección 7 D.2, campo funcionarioNombre: nombre completo como se digitó.
    /// </summary>
    public string NombresApellidos { get; set; } = null!;

    public bool IndActivo { get; set; }

    public DateTime FecCrea { get; set; }

    public long UsrCrea { get; set; }

    public DateTime? FecModifica { get; set; }

    public long? UsrModifica { get; set; }
}
