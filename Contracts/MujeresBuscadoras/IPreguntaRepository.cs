using Entities.Models.MujeresBuscadoras;

namespace Contracts.MujeresBuscadoras
{
    public interface IPreguntaRepository
    {
        /// <summary>
        /// Todas las filas de RUMB.PREGUNTA (catálogo de preguntas, unas 200), sin seguimiento de cambios.
        /// </summary>
        Task<List<Pregunta>> GetPreguntasAsync();
    }
}
