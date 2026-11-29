using Entities.Models.MujeresBuscadoras;

namespace Contracts.MujeresBuscadoras
{
    public interface IMiPersonaRepository
    {
        /// <summary>
        /// Busca en RUV_TRANSVERSALES.MI_PERSONAS por tipo y número de documento.
        /// </summary>
        Task<IEnumerable<MiPersona>> GetMiPersonasByDocAsync(long idTipoDoc, string numDoc);

        /// <summary>
        /// Documento de cada PER_ID que existe en MI_PERSONAS (los que no existen no aparecen).
        /// </summary>
        Task<Dictionary<long, string?>> GetDocumentosAsync(IReadOnlyCollection<long> perIds);

        /// <summary>
        /// Personas de MI_PERSONAS con esos PER_ID (los que no existen no aparecen).
        /// </summary>
        Task<IEnumerable<MiPersona>> GetPersonasAsync(IReadOnlyCollection<long> perIds);

        /// <summary>
        /// Inserta la persona en MI_PERSONAS y devuelve su PER_ID. Con <paramref name="secuenciaPerId"/> el PER_ID sale
        /// de esa secuencia; sin ella, lo asigna la base (trigger o valor por defecto). Participa en la transacción en curso.
        /// </summary>
        Task<long> CreateMiPersonaAsync(MiPersona persona, string? secuenciaPerId);

        /// <summary>
        /// Escribe la fecha de nacimiento solo si la persona no la tiene (PER_FCH_NACIMIENTO en NULL). Participa en la
        /// transacción en curso y devuelve si actualizó la fila.
        /// </summary>
        Task<bool> CompletarFechaNacimientoAsync(long perId, DateTime fechaNacimiento);
    }
}
