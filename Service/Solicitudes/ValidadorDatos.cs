using System.Collections;
using System.ComponentModel.DataAnnotations;

namespace Service.Solicitudes
{
    /// <summary>
    /// Valida las anotaciones de un DTO y de todos sus objetos y listas anidados.
    /// Se usa con la parte JSON del multipart, que no pasa por la validación automática de MVC.
    /// </summary>
    internal static class ValidadorDatos
    {
        public static List<string> Validar(object raiz)
        {
            var errores = new List<string>();
            Recorrer(raiz, string.Empty, errores);
            return errores;
        }

        private static void Recorrer(object objeto, string ruta, List<string> errores)
        {
            var resultados = new List<ValidationResult>();
            Validator.TryValidateObject(objeto, new ValidationContext(objeto), resultados, validateAllProperties: true);
            errores.AddRange(resultados.Select(r => $"{ruta}{string.Join(", ", r.MemberNames)} {r.ErrorMessage}"));

            foreach (var propiedad in objeto.GetType().GetProperties())
            {
                if (propiedad.GetIndexParameters().Length > 0)
                    continue;

                var valor = propiedad.GetValue(objeto);
                if (valor is null or string)
                    continue;

                if (valor is IEnumerable lista)
                {
                    var i = 0;
                    foreach (var elemento in lista)
                    {
                        if (elemento is not null && EsDto(elemento.GetType()))
                            Recorrer(elemento, $"{ruta}{propiedad.Name}[{i}].", errores);
                        i++;
                    }
                }
                else if (EsDto(valor.GetType()))
                {
                    Recorrer(valor, $"{ruta}{propiedad.Name}.", errores);
                }
            }
        }

        private static bool EsDto(Type tipo) =>
            tipo.Namespace?.StartsWith("Shared.DataTransferObjects", StringComparison.Ordinal) == true;
    }
}
