using AutoMapper;
using Contracts;
using Contracts.MujeresBuscadoras;
using Entities.Models.MujeresBuscadoras;
using Microsoft.Extensions.Configuration;
using Service.Contracts.Borradores;
using Shared.DataTransferObjects;
using Shared.DataTransferObjects.Borradores;
using Shared.Transversal;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Service.Borradores
{
    internal sealed class BorradorService : BaseServiceMujeresBuscadoras, IBorradorService
    {
        private const int TamanoMaximoPagina = 100;
        private const int LongitudMaximaCampo = 100;
        private const int LongitudMaximaNombreArchivo = 255;

        /// <summary>
        /// Conserva las tildes y la ñ como UTF-8 al guardar el JSON.
        /// </summary>
        private static readonly JsonSerializerOptions OpcionesDocumento = new()
        {
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        private readonly IConfiguration _configuration;

        public BorradorService(
            IRepositoryMujeresBuscadorasManager repository,
            ILoggerManager logger,
            IMapper mapper,
            IConfiguration configuration)
            : base(repository, logger, mapper)
        {
            _configuration = configuration;
        }

        public async Task<RespuestaDto> GetBorradoresAsync(BorradorFiltroDto filtro)
        {
            try
            {
                if (filtro is null)
                    return CrearRespuesta(null, 400, true, "El objeto BorradorFiltroDto no puede ser nulo.");

                if (filtro.PaginaActual is null or < 1 || filtro.TamanoPagina is null or < 1 or > TamanoMaximoPagina)
                    return CrearRespuesta(null, 422, true, $"La página debe ser mayor a 0 y el tamaño debe estar entre 1 y {TamanoMaximoPagina}.");

                var ahora = DateTime.Now;
                var resultado = await _repository.SolicitudBorrador.GetBorradoresByFiltroAsync(filtro, filtro.IdUsuario!.Value, ahora);
                resultado.Items = resultado.Items
                    .Select(b => b with { DiasRestantes = CalcularDiasRestantes(b.FechaVencimiento, ahora) })
                    .ToList();

                return CrearRespuesta(resultado);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al consultar la bandeja de borradores: {ex.Message}", ex);
                return CrearRespuesta(null, 500, true, "Error al consultar los borradores.");
            }
        }

        public async Task<RespuestaDto> GetBorradorAsync(long idBorrador, long idUsuario)
        {
            try
            {
                var ahora = DateTime.Now;
                var borrador = await _repository.SolicitudBorrador.GetBorradorAsync(idBorrador, idUsuario, ahora, trackChanges: false);
                return borrador is null ? NoEncontrado() : CrearRespuesta(ConstruirDto(borrador, ahora));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al consultar el borrador {idBorrador}: {ex.Message}", ex);
                return CrearRespuesta(null, 500, true, "Error al consultar el borrador.");
            }
        }

        public async Task<RespuestaDto> CreateBorradorAsync(BorradorForCreationDto borradorForCreation)
        {
            try
            {
                if (borradorForCreation is null)
                    return CrearRespuesta(null, 400, true, "El objeto BorradorForCreationDto no puede ser nulo.");

                var parametros = ObtenerParametros();
                var validacion = ValidarDocumento(borradorForCreation.Documento, parametros, out var contenido);
                if (validacion is not null)
                    return validacion;

                var ahora = DateTime.Now;
                var borrador = new SolicitudBorrador
                {
                    DatosJson = contenido,
                    VersionFila = 1,
                    FecVence = ahora.AddDays(parametros.DiasVigencia),
                    UsrCrea = borradorForCreation.IdUsuario!.Value,
                    FecCrea = ahora
                };
                AplicarResumen(borrador, borradorForCreation);

                _repository.SolicitudBorrador.CreateBorrador(borrador);
                await _repository.SaveAsync();

                return CrearRespuesta(ConstruirDto(borrador, ahora));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al crear el borrador: {ex.Message}", ex);
                return CrearRespuesta(null, 500, true, "Error al crear el borrador.");
            }
        }

        public async Task<RespuestaDto> UpdateBorradorAsync(long idBorrador, BorradorForUpdateDto borradorForUpdate)
        {
            try
            {
                if (borradorForUpdate is null)
                    return CrearRespuesta(null, 400, true, "El objeto BorradorForUpdateDto no puede ser nulo.");

                var parametros = ObtenerParametros();
                var validacion = ValidarDocumento(borradorForUpdate.Documento, parametros, out var contenido);
                if (validacion is not null)
                    return validacion;

                var idUsuario = borradorForUpdate.IdUsuario!.Value;
                var ahora = DateTime.Now;
                var borrador = await _repository.SolicitudBorrador.GetBorradorAsync(idBorrador, idUsuario, ahora, trackChanges: true);
                if (borrador is null)
                    return NoEncontrado();

                if (borrador.VersionFila != borradorForUpdate.VersionFila)
                    return Conflicto();

                var actuales = await _repository.SolicitudBorradorArchivo.GetIdsByBorradorAsync(idBorrador);
                var vigentes = (borradorForUpdate.IdsArchivos ?? Enumerable.Empty<long>()).Distinct().ToList();
                if (vigentes.Except(actuales).Any())
                    return CrearRespuesta(null, 422, true, "El borrador hace referencia a un archivo que no le pertenece.");

                var aEliminar = actuales.Except(vigentes).ToList();

                // Guardar sin cambios (por ejemplo, al moverse entre secciones) no cuenta como edición.
                if (aEliminar.Count == 0 && !CambioContenido(borrador, borradorForUpdate, contenido))
                    return CrearRespuesta(ConstruirDto(borrador, ahora));

                borrador.DatosJson = contenido;
                borrador.VersionFila++;
                borrador.FecVence = ahora.AddDays(parametros.DiasVigencia);
                borrador.FecModifica = ahora;
                borrador.UsrModifica = idUsuario;
                AplicarResumen(borrador, borradorForUpdate);

                var guardado = false;
                await _repository.EjecutarEnTransaccionAsync(async () =>
                {
                    guardado = await _repository.SaveConConcurrenciaAsync();
                    if (guardado)
                        await _repository.SolicitudBorradorArchivo.DeleteArchivosAsync(idBorrador, aEliminar);
                });

                return guardado ? CrearRespuesta(ConstruirDto(borrador, ahora)) : Conflicto();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al guardar el borrador {idBorrador}: {ex.Message}", ex);
                return CrearRespuesta(null, 500, true, "Error al guardar el borrador.");
            }
        }

        public async Task<RespuestaDto> DeleteBorradorAsync(long idBorrador, long idUsuario)
        {
            try
            {
                var eliminados = await _repository.SolicitudBorrador.DeleteBorradorAsync(idBorrador, idUsuario, DateTime.Now);
                return eliminados == 0
                    ? NoEncontrado()
                    : CrearRespuesta(new { IdBorrador = idBorrador }, message: "El borrador se eliminó.");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al eliminar el borrador {idBorrador}: {ex.Message}", ex);
                return CrearRespuesta(null, 500, true, "Error al eliminar el borrador.");
            }
        }

        public async Task<RespuestaDto> CreateArchivoAsync(long idBorrador, BorradorArchivoForCreationDto archivoForCreation)
        {
            try
            {
                if (archivoForCreation is null)
                    return CrearRespuesta(null, 400, true, "El objeto BorradorArchivoForCreationDto no puede ser nulo.");

                var parametros = ObtenerParametros();
                var validacion = ValidarArchivo(archivoForCreation, parametros, out var nombreArchivo, out var tipoContenido);
                if (validacion is not null)
                    return validacion;

                var ahora = DateTime.Now;
                if (!await _repository.SolicitudBorrador.ExisteBorradorAsync(idBorrador, archivoForCreation.IdUsuario, ahora))
                    return NoEncontrado();

                var actuales = await _repository.SolicitudBorradorArchivo.GetIdsByBorradorAsync(idBorrador);
                if (actuales.Count >= parametros.MaximoArchivosPorBorrador)
                    return CrearRespuesta(null, 422, true, $"El borrador admite máximo {parametros.MaximoArchivosPorBorrador} archivos.");

                var archivo = new SolicitudBorradorArchivo
                {
                    IdBorrador = idBorrador,
                    Campo = archivoForCreation.Campo.Trim(),
                    NombreArchivo = nombreArchivo,
                    TipoContenido = tipoContenido,
                    TamanoBytes = archivoForCreation.Contenido.Length,
                    Contenido = archivoForCreation.Contenido,
                    UsrCrea = archivoForCreation.IdUsuario,
                    FecCrea = ahora
                };

                _repository.SolicitudBorradorArchivo.CreateArchivo(archivo);
                await _repository.SaveAsync();

                return CrearRespuesta(_mapper.Map<BorradorArchivoDto>(archivo));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al guardar un archivo del borrador {idBorrador}: {ex.Message}", ex);
                return CrearRespuesta(null, 500, true, "Error al guardar el archivo.");
            }
        }

        public async Task<RespuestaDto> GetArchivoAsync(long idBorrador, long idArchivo, long idUsuario)
        {
            try
            {
                if (!await _repository.SolicitudBorrador.ExisteBorradorAsync(idBorrador, idUsuario, DateTime.Now))
                    return NoEncontrado();

                var archivo = await _repository.SolicitudBorradorArchivo.GetArchivoAsync(idBorrador, idArchivo);
                return archivo is null
                    ? CrearRespuesta(null, 404, true, "El archivo no existe en este borrador.")
                    : CrearRespuesta(_mapper.Map<BorradorArchivoDescargaDto>(archivo));
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error al consultar un archivo del borrador {idBorrador}: {ex.Message}", ex);
                return CrearRespuesta(null, 500, true, "Error al consultar el archivo.");
            }
        }

        public Task<int> EliminarVencidosAsync() => _repository.SolicitudBorrador.DeleteVencidosAsync(DateTime.Now);

        // ------------------------------------------------------------------ Validaciones

        private static RespuestaDto? ValidarDocumento(JsonElement? documento, ParametrosBorradores parametros, out byte[] contenido)
        {
            contenido = Array.Empty<byte>();

            if (documento is not { ValueKind: JsonValueKind.Object } objeto)
                return CrearRespuesta(null, 422, true, "El documento del borrador debe ser un objeto JSON.");

            contenido = JsonSerializer.SerializeToUtf8Bytes(objeto, OpcionesDocumento);
            return contenido.Length > parametros.TamanoMaximoDocumentoBytes
                ? CrearRespuesta(null, 413, true, "El borrador supera el tamaño máximo permitido.")
                : null;
        }

        private static RespuestaDto? ValidarArchivo(BorradorArchivoForCreationDto archivo, ParametrosBorradores parametros,
            out string nombreArchivo, out string tipoContenido)
        {
            nombreArchivo = Path.GetFileName((archivo.NombreArchivo ?? string.Empty).Replace('\\', '/')).Trim();
            tipoContenido = string.Empty;

            if (archivo.IdUsuario <= 0)
                return CrearRespuesta(null, 422, true, "El id del usuario debe ser mayor a 0.");

            if (string.IsNullOrWhiteSpace(archivo.Campo) || archivo.Campo.Trim().Length > LongitudMaximaCampo)
                return CrearRespuesta(null, 422, true, $"El campo del archivo es obligatorio y admite máximo {LongitudMaximaCampo} caracteres.");

            if (nombreArchivo.Length is 0 or > LongitudMaximaNombreArchivo)
                return CrearRespuesta(null, 422, true, $"El nombre del archivo es obligatorio y admite máximo {LongitudMaximaNombreArchivo} caracteres.");

            if (archivo.Contenido is null || archivo.Contenido.Length == 0)
                return CrearRespuesta(null, 422, true, "El archivo está vacío.");

            if (archivo.Contenido.Length > parametros.TamanoMaximoArchivoBytes)
                return CrearRespuesta(null, 413, true, "El archivo supera el tamaño máximo permitido.");

            if (TiposArchivo.Obtener(nombreArchivo) is not { } tipo)
                return CrearRespuesta(null, 422, true, "El tipo de archivo no está permitido. Use imágenes, PDF, Word o Excel.");

            tipoContenido = tipo;
            return null;
        }

        // ------------------------------------------------------------------ Utilidades

        private BorradorDto ConstruirDto(SolicitudBorrador borrador, DateTime ahora)
        {
            using var documento = JsonDocument.Parse(borrador.DatosJson);
            return _mapper.Map<BorradorDto>(borrador) with
            {
                Documento = documento.RootElement.Clone(),
                DiasRestantes = CalcularDiasRestantes(borrador.FecVence, ahora)
            };
        }

        private static bool CambioContenido(SolicitudBorrador borrador, BorradorForManipulationDto datos, byte[] contenido) =>
            borrador.NumDocumento != LimpiarTexto(datos.NumeroDocumento)
            || borrador.NombreSolicitante != LimpiarTexto(datos.NombreSolicitante)
            || !JsonNode.DeepEquals(JsonNode.Parse(borrador.DatosJson), JsonNode.Parse(contenido));

        private static void AplicarResumen(SolicitudBorrador borrador, BorradorForManipulationDto datos)
        {
            borrador.NumDocumento = LimpiarTexto(datos.NumeroDocumento);
            borrador.NombreSolicitante = LimpiarTexto(datos.NombreSolicitante);
            borrador.NombreBusqueda = FormatoTexto.NormalizarBusqueda(datos.NombreSolicitante);
        }

        private static string? LimpiarTexto(string? texto) =>
            string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();

        private static int CalcularDiasRestantes(DateTime fechaVencimiento, DateTime ahora) =>
            (fechaVencimiento.Date - ahora.Date).Days;

        private static RespuestaDto NoEncontrado() =>
            CrearRespuesta(null, 404, true, "Este borrador ya no existe: fue eliminado o venció.");

        private static RespuestaDto Conflicto() =>
            CrearRespuesta(null, 409, true, "Este borrador cambió en otra pestaña. Recargue la página para continuar.");

        private ParametrosBorradores ObtenerParametros()
        {
            var valores = new ParametrosBorradores();

            int Leer(string nombre, int defecto) =>
                int.TryParse(_configuration[$"{ParametrosBorradores.Seccion}:{nombre}"], out var valor) && valor > 0 ? valor : defecto;

            return new ParametrosBorradores
            {
                DiasVigencia = Leer(nameof(ParametrosBorradores.DiasVigencia), valores.DiasVigencia),
                MinutosLimpieza = Leer(nameof(ParametrosBorradores.MinutosLimpieza), valores.MinutosLimpieza),
                TamanoMaximoDocumentoBytes = Leer(nameof(ParametrosBorradores.TamanoMaximoDocumentoBytes), valores.TamanoMaximoDocumentoBytes),
                TamanoMaximoArchivoBytes = Leer(nameof(ParametrosBorradores.TamanoMaximoArchivoBytes), valores.TamanoMaximoArchivoBytes),
                MaximoArchivosPorBorrador = Leer(nameof(ParametrosBorradores.MaximoArchivosPorBorrador), valores.MaximoArchivosPorBorrador)
            };
        }
    }
}
