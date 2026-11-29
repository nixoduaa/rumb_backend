using Entities.Models.MujeresBuscadoras;

namespace Contracts.MujeresBuscadoras
{
    public interface IDatosContactoRepository
    {
        void CreateDatosContacto(DatosContacto contacto);

        /// <summary>
        /// Contacto vigente de cada persona: uno por PER_ID y tipo de contacto (DATOS_CONTACTO no tiene ID_SOLICITUD: el
        /// contacto es de la persona). Si por algún motivo hay varias filas activas del mismo par, devuelve la más reciente.
        /// </summary>
        Task<IEnumerable<DatosContacto>> GetContactosVigentesAsync(IReadOnlyCollection<long> perIds, bool trackChanges);
    }
}
