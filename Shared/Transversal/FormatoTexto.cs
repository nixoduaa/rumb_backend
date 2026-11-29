using System.Globalization;
using System.Text;

namespace Shared.Transversal
{
    /// <summary>
    /// Formato de los textos que llegan de otras fuentes.
    /// </summary>
    public static class FormatoTexto
    {
        private static readonly CultureInfo CulturaColombia = CultureInfo.GetCultureInfo("es-CO");

        /// <summary>
        /// Deja cada palabra con la primera letra en mayúscula y el resto en minúscula
        /// (MARIA DEL CARMEN -> Maria Del Carmen). Un valor nulo o vacío se devuelve como nulo.
        /// </summary>
        public static string? NombrePropio(string? texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return null;

            return CulturaColombia.TextInfo.ToTitleCase(texto.Trim().ToLower(CulturaColombia));
        }

        /// <summary>
        /// Deja el texto en mayúsculas y sin tildes para comparar búsquedas (María Núñez -> MARIA NUNEZ).
        /// Un valor nulo o vacío se devuelve como nulo.
        /// </summary>
        public static string? NormalizarBusqueda(string? texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return null;

            var sinTildes = texto.Trim()
                .Normalize(NormalizationForm.FormD)
                .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                .ToArray();

            return new string(sinTildes).Normalize(NormalizationForm.FormC).ToUpperInvariant();
        }
    }
}
