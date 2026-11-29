using Microsoft.Extensions.Configuration;
using Shared.Transversal;

namespace Service.Solicitudes
{
    /// <summary>
    /// Lee la sección "ParametrosRumb" de appsettings. Un valor ausente o inválido conserva el valor por defecto.
    /// </summary>
    internal static class LectorParametrosRumb
    {
        public static ParametrosRumb Leer(IConfiguration configuration)
        {
            var defecto = new ParametrosRumb();

            long Numero(string nombre, long valor) =>
                long.TryParse(configuration[$"{ParametrosRumb.Seccion}:{nombre}"], out var leido) && leido > 0 ? leido : valor;

            long[] Lista(string nombre, long[] valor)
            {
                var leidos = configuration.GetSection($"{ParametrosRumb.Seccion}:{nombre}").GetChildren()
                    .Select(h => long.TryParse(h.Value, out var v) ? v : 0)
                    .Where(v => v > 0)
                    .ToArray();
                return leidos.Length > 0 ? leidos : valor;
            }

            return new ParametrosRumb
            {
                IdEstadoTransmitida = Numero(nameof(ParametrosRumb.IdEstadoTransmitida), defecto.IdEstadoTransmitida),
                IdEstadoSinValorador = Numero(nameof(ParametrosRumb.IdEstadoSinValorador), defecto.IdEstadoSinValorador),
                EstadosSolicitud = Lista(nameof(ParametrosRumb.EstadosSolicitud), defecto.EstadosSolicitud),
                EstadosValoracion = Lista(nameof(ParametrosRumb.EstadosValoracion), defecto.EstadosValoracion),
                IdRolDeclarante = Numero(nameof(ParametrosRumb.IdRolDeclarante), defecto.IdRolDeclarante),
                IdRolFuncionario = Numero(nameof(ParametrosRumb.IdRolFuncionario), defecto.IdRolFuncionario),
                RespuestaSi = Numero(nameof(ParametrosRumb.RespuestaSi), defecto.RespuestaSi),
                RespuestaNo = Numero(nameof(ParametrosRumb.RespuestaNo), defecto.RespuestaNo),
                RespuestaNsNr = Numero(nameof(ParametrosRumb.RespuestaNsNr), defecto.RespuestaNsNr),
                RespuestaSoloTexto = Numero(nameof(ParametrosRumb.RespuestaSoloTexto), defecto.RespuestaSoloTexto),
                RespuestasTernarias = Lista(nameof(ParametrosRumb.RespuestasTernarias), defecto.RespuestasTernarias),
                EscalaFrecuencia = Lista(nameof(ParametrosRumb.EscalaFrecuencia), defecto.EscalaFrecuencia),
                TiposSolicitud = Lista(nameof(ParametrosRumb.TiposSolicitud), defecto.TiposSolicitud),
                RolesPersona = Lista(nameof(ParametrosRumb.RolesPersona), defecto.RolesPersona),
                TiposFirma = Lista(nameof(ParametrosRumb.TiposFirma), defecto.TiposFirma),
                IdTipoSinDocumento = Numero(nameof(ParametrosRumb.IdTipoSinDocumento), defecto.IdTipoSinDocumento),
                IdTipoDocumentoFuncionario = Numero(nameof(ParametrosRumb.IdTipoDocumentoFuncionario), defecto.IdTipoDocumentoFuncionario),
                SecuenciaPerId = configuration[$"{ParametrosRumb.Seccion}:{nameof(ParametrosRumb.SecuenciaPerId)}"]?.Trim() is { Length: > 0 } secuencia
                    ? secuencia
                    : defecto.SecuenciaPerId,
                TamanoMaximoArchivoBytes = (int)Numero(nameof(ParametrosRumb.TamanoMaximoArchivoBytes), defecto.TamanoMaximoArchivoBytes),
                MaximoArchivos = (int)Numero(nameof(ParametrosRumb.MaximoArchivos), defecto.MaximoArchivos)
            };
        }
    }
}
