using System.Globalization;

namespace Service.Solicitudes
{
    /// <summary>
    /// Número único de la solicitud (NUM_FUD = CODIGO_VALIDACION), según la guía de la colilla:
    /// documento de la solicitante (10 dígitos) + día del mes (2) + hora y minuto (4, hora de Colombia)
    /// + canal (1 web, 2 móvil) + modalidad (1 en línea, 2 sin conexión) + Vivanto ID del funcionario (mínimo 5 dígitos).
    /// En la base va sin guiones; en la colilla, con guiones: 1002366063-20-1432-1-1-00347.
    /// </summary>
    public static class GeneradorNumeroSolicitud
    {
        public const int CanalWeb = 1;
        public const int ModalidadEnLinea = 1;
        public const int LongitudMaxima = 30;

        private const int DigitosDocumento = 10;
        private const int DigitosFuncionario = 5;

        /// <summary>
        /// Colombia no tiene horario de verano: siempre UTC-5.
        /// </summary>
        public static DateTime HoraColombia(DateTime utc) => utc.AddHours(-5);

        public static (string Numero, string NumeroColilla) Generar(string? documento, DateTime horaColombia, int canal, int modalidad, long idFuncionario)
        {
            // Un documento con letras (pasaporte) o sin documento deja solo sus dígitos.
            var digitos = new string((documento ?? string.Empty).Where(char.IsAsciiDigit).ToArray());
            string[] partes =
            [
                digitos.PadLeft(DigitosDocumento, '0'),
                horaColombia.ToString("dd", CultureInfo.InvariantCulture),
                horaColombia.ToString("HHmm", CultureInfo.InvariantCulture),
                canal.ToString(CultureInfo.InvariantCulture),
                modalidad.ToString(CultureInfo.InvariantCulture),
                idFuncionario.ToString(CultureInfo.InvariantCulture).PadLeft(DigitosFuncionario, '0')
            ];
            return (string.Concat(partes), string.Join("-", partes));
        }

        /// <summary>
        /// Pone los guiones a un número guardado. Las partes fijas se cuentan desde el final con el largo del id del funcionario.
        /// </summary>
        public static string Formatear(string numero, long idFuncionario)
        {
            var largoFuncionario = Math.Max(DigitosFuncionario, idFuncionario.ToString(CultureInfo.InvariantCulture).Length);
            var largoFinal = 2 + 4 + 1 + 1 + largoFuncionario;
            if (numero.Length <= largoFinal)
                return numero;

            var documento = numero[..^largoFinal];
            var resto = numero[^largoFinal..];
            return string.Join("-", documento, resto[..2], resto[2..6], resto[6..7], resto[7..8], resto[8..]);
        }
    }
}
