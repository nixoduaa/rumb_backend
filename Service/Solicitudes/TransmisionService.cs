using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using AutoMapper;
using Contracts;
using Contracts.MujeresBuscadoras;
using Entities.Models.MujeresBuscadoras;
using Microsoft.Extensions.Configuration;
using Service.Contracts.Solicitudes;
using Shared.DataTransferObjects;
using Shared.DataTransferObjects.Solicitudes.Transmision;
using Shared.Transversal;

namespace Service.Solicitudes
{
    /// <summary>
    /// Transmisión de una solicitud: valida el formulario, guarda los archivos en disco y crea en una sola
    /// transacción la solicitud con todas sus tablas; al final elimina el borrador de origen.
    /// </summary>
    internal sealed class TransmisionService : BaseServiceMujeresBuscadoras, ITransmisionService
    {
        // Bloques de RUMB.PREGUNTA (filas cuyo ID_PADRE es su propio id) que admite cada tabla de respuestas.
        // Versión final de las preguntas (2026-11-25, version_final_preguntas_rumb_2026-11-25.sql): ids 1 a 170
        // en el orden del formulario. Si cambia, cambian juntos el script, estos bloques y rumbTransmisionPreguntas.ts del front.
        private static readonly HashSet<long> BloquesEstadoActual = [1];
        // Preguntas del bloque 1 que se excluyen entre sí: 3 "encontrada con vida" y 5 "encontrada sin vida".
        private static readonly HashSet<long> EstadosEncontrada = [3, 5];
        // Sección 4 B a G y Sección 5 A (Búsqueda Continua).
        private static readonly HashSet<long> BloquesLaboresBusqueda = [7, 29, 46, 56, 61, 70, 81];
        // Sección 5 B y C.
        private static readonly HashSet<long> BloquesViolencias = [88, 118];
        // Sección 5 D (los subbloques D.1 a D.5 cuelgan de él).
        private static readonly HashSet<long> BloquesDanos = [129];

        private const int LongitudMaximaNombreArchivo = 255;

        private readonly IConfiguration _configuration;

        public TransmisionService(
            IRepositoryMujeresBuscadorasManager repository,
            ILoggerManager logger,
            IMapper mapper,
            IConfiguration configuration)
            : base(repository, logger, mapper)
        {
            _configuration = configuration;
        }

        public async Task<RespuestaDto> TransmitirAsync(TransmisionSolicitudDto datos, IReadOnlyList<ArchivoTransmisionDto> archivos)
        {
            var escritos = new List<string>();
            try
            {
                if (datos is null)
                    return CrearRespuesta(null, 400, true, "Los datos de la solicitud no pueden ser nulos.");

                var errores = ValidadorDatos.Validar(datos);
                if (errores.Count > 0)
                    return Invalida(errores);

                var parametros = LectorParametrosRumb.Leer(_configuration);
                var preguntas = (await _repository.Pregunta.GetPreguntasAsync()).ToDictionary(p => p.IdPregunta);
                var archivosPorClave = new Dictionary<string, ArchivoValido>(StringComparer.Ordinal);
                ValidarReglas(datos, archivos, parametros, preguntas, archivosPorClave, errores);

                ValidarIdentificacion(datos.Personas, parametros, errores);

                var perIds = datos.Personas.Where(p => p.PerId is not null).Select(p => p.PerId!.Value).Distinct().ToList();
                var documentos = await _repository.MiPersona.GetDocumentosAsync(perIds);
                errores.AddRange(perIds.Where(id => !documentos.ContainsKey(id))
                    .Select(id => $"Personas: el PER_ID {id} no existe en MI_PERSONAS."));
                if (errores.Count > 0)
                    return Invalida(errores);

                // Quien llega sin PER_ID se busca por documento; si no está, se crea dentro de la transacción.
                await BuscarEnMaestroAsync(datos.Personas, parametros);
                ValidarPersonasRepetidas(datos.Personas, errores);
                if (errores.Count > 0)
                    return Invalida(errores);

                var idUsuario = datos.IdUsuario!.Value;
                var ahora = DateTime.Now;
                var solicitante = datos.Personas.Single(p => p.EsSolicitante);
                var (numero, numeroColilla) = GeneradorNumeroSolicitud.Generar(
                    solicitante.PerId is long idSolicitante && documentos.TryGetValue(idSolicitante, out var documento)
                        ? documento
                        : solicitante.NumeroDocumento,
                    GeneradorNumeroSolicitud.HoraColombia(DateTime.UtcNow),
                    GeneradorNumeroSolicitud.CanalWeb,
                    GeneradorNumeroSolicitud.ModalidadEnLinea,
                    idUsuario);

                if (numero.Length > GeneradorNumeroSolicitud.LongitudMaxima)
                    return Invalida([$"El número de la solicitud ({numero}) supera {GeneradorNumeroSolicitud.LongitudMaxima} caracteres: revise el documento de la solicitante."]);

                if (await _repository.Solicitud.ExisteNumeroAsync(numero))
                    return YaTransmitida(numero);

                Solicitud solicitud = null!;
                await _repository.EjecutarEnTransaccionAsync(async () =>
                {
                    // Lo que se escribe en MI_PERSONAS y FUNCIONARIO va en la misma transacción: si la solicitud falla, no queda.
                    await CompletarFechasNacimientoAsync(datos.Personas);
                    await CrearPersonasNuevasAsync(datos.Personas, parametros);
                    var perIdFuncionario = await RegistrarFuncionarioAsync(datos.Verificacion!, parametros, idUsuario, ahora);

                    var construccion = new ConstructorSolicitud(datos, parametros, idUsuario, ahora, numero, perIdFuncionario);
                    solicitud = construccion.Construir();
                    await GuardarContactosAsync(construccion.Contactos, idUsuario, ahora);

                    // Si algo falla, los archivos escritos se borran en el catch.
                    foreach (var soporte in datos.Soportes)
                    {
                        var archivo = archivosPorClave[soporte.ClaveArchivo!];
                        var ruta = Escribir(archivo, numero, "soportes", escritos);
                        solicitud.DocumentoAportados.Add(new DocumentoAportado
                        {
                            UrlDocumento = ruta,
                            NomDocumento = archivo.Nombre,
                            TamanoDocumento = archivo.Contenido.Length,
                            TipoContenido = archivo.TipoContenido,
                            IndActivo = true,
                            FecCrea = ahora,
                            UsrCrea = idUsuario
                        });
                    }

                    foreach (var firma in datos.Firmas)
                    {
                        var archivo = archivosPorClave[firma.ClaveArchivo!];
                        var ruta = Escribir(archivo, numero, "firmas", escritos);
                        // La firma cuelga de la fila de ROL_PERSONA_SOLICITUD de quien firma: de ahí salen la solicitud y el rol.
                        construccion.Firmante(firma.ClavePersona, firma.IdRolFirmante!.Value).AutenticacionSolicitudes.Add(new AutenticacionSolicitud
                        {
                            IdTipoAutenticacion = firma.IdTipoAutenticacion!.Value,
                            UrlDocumento = ruta,
                            NomDocumento = archivo.Nombre,
                            TamanoDocumento = archivo.Contenido.Length,
                            TipoContenido = archivo.TipoContenido,
                            IndActivo = true,
                            FecCrea = ahora,
                            UsrCrea = idUsuario
                        });
                    }

                    _repository.Solicitud.CreateSolicitud(solicitud);
                    await _repository.SaveAsync();

                    // El borrador se elimina con la solicitud. Si ya venció o no es del funcionario, no se toca.
                    if (datos.IdBorrador is long idBorrador)
                        await _repository.SolicitudBorrador.DeleteBorradorAsync(idBorrador, idUsuario, ahora);
                });

                return CrearRespuesta(new TransmisionResultadoDto
                {
                    IdSolicitud = solicitud.IdSolicitud,
                    NumeroSolicitud = numero,
                    NumeroSolicitudColilla = numeroColilla,
                    FechaTransmision = ahora
                });
            }
            catch (Exception ex)
            {
                BorrarArchivos(escritos);
                if (EsNumeroRepetido(ex))
                    return YaTransmitida(null);

                _logger.LogError($"Error al transmitir la solicitud: {ex.Message}", ex);
                return CrearRespuesta(null, 500, true, "Error al transmitir la solicitud. No se guardó nada; intente de nuevo.");
            }
        }

        // ------------------------------------------------------------------ Validaciones

        private static void ValidarReglas(
            TransmisionSolicitudDto datos,
            IReadOnlyList<ArchivoTransmisionDto> archivos,
            ParametrosRumb parametros,
            IReadOnlyDictionary<long, Pregunta> preguntas,
            Dictionary<string, ArchivoValido> archivosPorClave,
            List<string> errores)
        {
            if (!parametros.TiposSolicitud.Contains(datos.IdTipoSolicitud!.Value))
                errores.Add($"IdTipoSolicitud: {datos.IdTipoSolicitud} no es un tipo de solicitud válido.");

            // --- Personas
            var personas = datos.Personas;
            var solicitantes = personas.Count(p => p.EsSolicitante);
            if (solicitantes != 1)
                errores.Add($"Personas: debe haber exactamente una solicitante y hay {solicitantes}.");

            foreach (var clave in personas.GroupBy(p => p.Clave).Where(g => g.Count() > 1).Select(g => g.Key))
                errores.Add($"Personas: la clave \"{clave}\" está repetida.");

            var caracterizadas = personas.Where(p => p.Caracterizacion is not null).ToList();

            foreach (var persona in personas)
            {
                foreach (var rol in persona.IdsRol.Where(r => !parametros.RolesPersona.Contains(r) || r == parametros.IdRolFuncionario))
                    errores.Add($"Personas \"{persona.Clave}\": el rol {rol} no es válido para una persona de la solicitud.");

                if (persona.Caracterizacion is not null && persona.FechaNacimiento is null)
                    errores.Add($"Personas \"{persona.Clave}\": FechaNacimiento es obligatoria.");

                if (persona.EsSolicitante && (persona.Caracterizacion is null || !persona.IdsRol.Contains(parametros.IdRolDeclarante)))
                    errores.Add($"Personas \"{persona.Clave}\": la solicitante debe tener caracterización y el rol {parametros.IdRolDeclarante}.");
            }

            // --- Sección 3
            foreach (var desaparecida in datos.Desaparecidas)
            {
                var persona = caracterizadas.FirstOrDefault(p => p.Clave == desaparecida.ClavePersona);
                if (persona is null || persona.Caracterizacion!.IndPersonaDesaparecida != true)
                    errores.Add($"Desaparecidas: \"{desaparecida.ClavePersona}\" no es una persona de la Sección 2 marcada como desaparecida.");

                var nombre = $"Desaparecidas \"{desaparecida.ClavePersona}\"";
                ValidarRespuestas(desaparecida.Respuestas, BloquesEstadoActual, [parametros.RespuestaSi, parametros.RespuestaNo], preguntas, nombre, errores);

                // "Encontrada con vida" y "encontrada sin vida" no pueden ir las dos en SI.
                // "Continúa desaparecida" (2) es independiente de ambas (2026-11-25).
                var encontradaSi = desaparecida.Respuestas.Count(r =>
                    EstadosEncontrada.Contains(r.IdPregunta!.Value) && r.IdRespuesta == parametros.RespuestaSi);
                if (encontradaSi > 1)
                    errores.Add($"{nombre}: no puede estar encontrada con vida y sin vida a la vez.");
            }

            foreach (var clave in datos.Desaparecidas.GroupBy(d => d.ClavePersona).Where(g => g.Count() > 1).Select(g => g.Key))
                errores.Add($"Desaparecidas: \"{clave}\" está repetida.");

            // --- Secciones 4 y 5
            ValidarRespuestas(datos.LaboresBusqueda!.Respuestas, BloquesLaboresBusqueda,
                [parametros.RespuestaSi, parametros.RespuestaNo, parametros.RespuestaSoloTexto, .. parametros.RespuestasTernarias],
                preguntas, "LaboresBusqueda", errores);
            ValidarRespuestas(datos.Violencias!.Respuestas, BloquesViolencias,
                [parametros.RespuestaSi, parametros.RespuestaNo, parametros.RespuestaNsNr, parametros.RespuestaSoloTexto],
                preguntas, "Violencias", errores);
            ValidarRespuestas(datos.Danos, BloquesDanos,
                [parametros.RespuestaSoloTexto, .. parametros.EscalaFrecuencia],
                preguntas, "Danos", errores);

            // --- Archivos
            if (archivos.Count > parametros.MaximoArchivos)
                errores.Add($"Archivos: se admiten máximo {parametros.MaximoArchivos} archivos.");

            foreach (var archivo in archivos)
            {
                var nombre = Path.GetFileName((archivo.NombreArchivo ?? string.Empty).Replace('\\', '/')).Trim();
                var tipo = TiposArchivo.Obtener(nombre);
                if (string.IsNullOrWhiteSpace(archivo.Clave) || archivosPorClave.ContainsKey(archivo.Clave))
                    errores.Add($"Archivos: la clave \"{archivo.Clave}\" está vacía o repetida.");
                else if (nombre.Length is 0 or > LongitudMaximaNombreArchivo)
                    errores.Add($"Archivos \"{archivo.Clave}\": el nombre es obligatorio y admite máximo {LongitudMaximaNombreArchivo} caracteres.");
                else if (archivo.Contenido.Length == 0)
                    errores.Add($"Archivos \"{archivo.Clave}\": el archivo está vacío.");
                else if (archivo.Contenido.Length > parametros.TamanoMaximoArchivoBytes)
                    errores.Add($"Archivos \"{archivo.Clave}\": supera el tamaño máximo permitido.");
                else if (tipo is null)
                    errores.Add($"Archivos \"{archivo.Clave}\": el tipo de archivo no está permitido. Use imágenes, PDF, Word o Excel.");
                else
                    archivosPorClave[archivo.Clave] = new ArchivoValido(nombre, tipo, archivo.Contenido);
            }

            var usados = new HashSet<string>(StringComparer.Ordinal);
            foreach (var soporte in datos.Soportes)
            {
                if (!archivosPorClave.ContainsKey(soporte.ClaveArchivo!) || !usados.Add(soporte.ClaveArchivo!))
                    errores.Add($"Soportes: el archivo \"{soporte.ClaveArchivo}\" no llegó o se usa dos veces.");
            }

            // --- Firmas: una por rol firmante; la del funcionario no tiene persona.
            foreach (var firma in datos.Firmas)
            {
                var rol = firma.IdRolFirmante!.Value;
                var nombre = $"Firmas (rol {rol})";
                if (!parametros.RolesPersona.Contains(rol))
                    errores.Add($"{nombre}: el rol no es válido.");
                if (!parametros.TiposFirma.Contains(firma.IdTipoAutenticacion!.Value))
                    errores.Add($"{nombre}: el tipo de firma {firma.IdTipoAutenticacion} no es válido.");

                if (rol == parametros.IdRolFuncionario)
                {
                    if (firma.ClavePersona is not null)
                        errores.Add($"{nombre}: la firma del funcionario no lleva persona.");
                }
                else if (!personas.Any(p => p.Clave == firma.ClavePersona && p.IdsRol.Contains(rol)))
                {
                    errores.Add($"{nombre}: la persona \"{firma.ClavePersona}\" no tiene ese rol en la solicitud.");
                }

                if (!archivosPorClave.TryGetValue(firma.ClaveArchivo!, out var archivo) || !usados.Add(firma.ClaveArchivo!))
                    errores.Add($"{nombre}: el archivo \"{firma.ClaveArchivo}\" no llegó o se usa dos veces.");
                else if (!archivo.TipoContenido.StartsWith("image/", StringComparison.Ordinal) && archivo.TipoContenido != "application/pdf")
                    errores.Add($"{nombre}: la firma o huella debe ser una imagen o un PDF.");
            }

            foreach (var rol in datos.Firmas.GroupBy(f => f.IdRolFirmante).Where(g => g.Count() > 1).Select(g => g.Key))
                errores.Add($"Firmas: el rol {rol} tiene más de una firma.");
        }

        // ------------------------------------------------------------------ Personas y MI_PERSONAS

        private static bool TieneDocumento(PersonaTransmisionDto persona, ParametrosRumb parametros) =>
            persona.IdTipoDocumento is long tipo && tipo != parametros.IdTipoSinDocumento && !string.IsNullOrWhiteSpace(persona.NumeroDocumento);

        /// <summary>Sin PER_ID, la persona debe traer lo necesario para buscarla o crearla en MI_PERSONAS.</summary>
        private static void ValidarIdentificacion(List<PersonaTransmisionDto> personas, ParametrosRumb parametros, List<string> errores)
        {
            foreach (var persona in personas.Where(p => p.PerId is null))
            {
                var nombre = $"Personas \"{persona.Clave}\"";
                if (persona.IdTipoDocumento is null or <= 0)
                    errores.Add($"{nombre}: sin PER_ID, IdTipoDocumento es obligatorio.");
                else if (persona.IdTipoDocumento != parametros.IdTipoSinDocumento && string.IsNullOrWhiteSpace(persona.NumeroDocumento))
                    errores.Add($"{nombre}: sin PER_ID, NumeroDocumento es obligatorio.");
                if (string.IsNullOrWhiteSpace(persona.PrimerNombre) || string.IsNullOrWhiteSpace(persona.PrimerApellido))
                    errores.Add($"{nombre}: sin PER_ID, PrimerNombre y PrimerApellido son obligatorios.");
            }
        }

        /// <summary>
        /// Busca por tipo y número de documento a quien llega sin PER_ID. Si el documento tiene varios registros, toma el
        /// que coincide con los nombres digitados y, si ninguno coincide, el de menor PER_ID.
        /// </summary>
        private async Task BuscarEnMaestroAsync(List<PersonaTransmisionDto> personas, ParametrosRumb parametros)
        {
            var encontrados = new Dictionary<(long, string), List<MiPersona>>();
            for (var i = 0; i < personas.Count; i++)
            {
                var persona = personas[i];
                if (persona.PerId is not null || !TieneDocumento(persona, parametros))
                    continue;

                var llave = (persona.IdTipoDocumento!.Value, persona.NumeroDocumento!.Trim());
                if (!encontrados.TryGetValue(llave, out var registros))
                {
                    registros = (await _repository.MiPersona.GetMiPersonasByDocAsync(llave.Item1, llave.Item2)).ToList();
                    encontrados[llave] = registros;
                }
                if (registros.Count == 0)
                    continue;

                var elegido = registros.FirstOrDefault(r => MismoNombre(r, persona)) ?? registros[0];
                personas[i] = persona with { PerId = elegido.PerId };
            }
        }

        /// <summary>Una persona no puede estar dos veces en la Sección 2 (mismo PER_ID o, si es nueva, mismo documento).</summary>
        private static void ValidarPersonasRepetidas(List<PersonaTransmisionDto> personas, List<string> errores)
        {
            var caracterizadas = personas.Where(p => p.Caracterizacion is not null);
            foreach (var grupo in caracterizadas.GroupBy(p => p.PerId is long id
                         ? $"el PER_ID {id}"
                         : string.IsNullOrWhiteSpace(p.NumeroDocumento) ? $"clave:{p.Clave}" : $"el documento {p.NumeroDocumento!.Trim()}")
                     .Where(g => g.Count() > 1))
            {
                errores.Add($"Personas: {grupo.Key} está más de una vez en la Sección 2.");
            }
        }

        /// <summary>
        /// Crea en MI_PERSONAS a quien sigue sin PER_ID (no estaba en el maestro o no tiene documento) y le asigna el
        /// PER_ID nuevo. Si el apoyo y otra persona nueva tienen el mismo documento, se crea una sola vez.
        /// </summary>
        private async Task CrearPersonasNuevasAsync(List<PersonaTransmisionDto> personas, ParametrosRumb parametros)
        {
            var creadas = new Dictionary<(long, string), long>();
            for (var i = 0; i < personas.Count; i++)
            {
                var persona = personas[i];
                if (persona.PerId is not null)
                    continue;

                var conDocumento = TieneDocumento(persona, parametros);
                var llave = conDocumento ? (persona.IdTipoDocumento!.Value, persona.NumeroDocumento!.Trim()) : default;
                if (!conDocumento || !creadas.TryGetValue(llave, out var perId))
                {
                    perId = await _repository.MiPersona.CreateMiPersonaAsync(new MiPersona
                    {
                        PerTipodoc = persona.IdTipoDocumento,
                        PerDocumento = conDocumento ? persona.NumeroDocumento!.Trim() : null,
                        PerNombre1 = Mayusculas(persona.PrimerNombre),
                        PerNombre2 = Mayusculas(persona.SegundoNombre),
                        PerApellido1 = Mayusculas(persona.PrimerApellido),
                        PerApellido2 = Mayusculas(persona.SegundoApellido),
                        PerFchNacimiento = persona.FechaNacimiento?.Date
                    }, parametros.SecuenciaPerId);
                    if (conDocumento)
                        creadas[llave] = perId;
                }
                personas[i] = persona with { PerId = perId };
            }
        }

        /// <summary>
        /// La fecha de nacimiento ya no se guarda en RUMB: a quien está en MI_PERSONAS sin fecha se le escribe la digitada.
        /// Si ya tiene fecha, no se toca (el formulario la muestra bloqueada). Antes se consulta quién la tiene vacía: el
        /// UPDATE solo se envía para esas personas, porque cualquier escritura en MI_PERSONAS dispara sus triggers.
        /// </summary>
        private async Task CompletarFechasNacimientoAsync(List<PersonaTransmisionDto> personas)
        {
            var conFecha = personas
                .Where(p => p.PerId is not null && p.FechaNacimiento is not null)
                .GroupBy(p => p.PerId!.Value)
                .ToDictionary(g => g.Key, g => g.First().FechaNacimiento!.Value);
            if (conFecha.Count == 0)
                return;

            var sinFecha = (await _repository.MiPersona.GetPersonasAsync(conFecha.Keys.ToList()))
                .Where(m => m.PerFchNacimiento is null)
                .Select(m => m.PerId);
            foreach (var perId in sinFecha)
                await _repository.MiPersona.CompletarFechaNacimientoAsync(perId, conFecha[perId]);
        }

        /// <summary>
        /// DATOS_CONTACTO guarda el contacto vigente de cada persona, uno por PER_ID y tipo de contacto (344 principal, 348
        /// alterno o el rol del apoyo): si no existe se crea; si existe y cambió, se actualiza; si es igual, no se toca.
        /// </summary>
        private async Task GuardarContactosAsync(IReadOnlyList<DatosContacto> digitados, long idUsuario, DateTime ahora)
        {
            var perIds = digitados.Select(c => c.PerId).Distinct().ToList();
            var vigentes = (await _repository.DatosContacto.GetContactosVigentesAsync(perIds, trackChanges: true))
                .ToDictionary(c => (c.PerId, c.IdTipoContacto));

            foreach (var digitado in digitados)
            {
                var llave = (digitado.PerId, digitado.IdTipoContacto);
                if (!vigentes.TryGetValue(llave, out var guardado))
                {
                    _repository.DatosContacto.CreateDatosContacto(digitado);
                    vigentes[llave] = digitado;
                }
                else if (!ValoresContacto(guardado).SequenceEqual(ValoresContacto(digitado)))
                {
                    guardado.IdPaisContacto = digitado.IdPaisContacto;
                    guardado.IdDptoContacto = digitado.IdDptoContacto;
                    guardado.IdMpioContacto = digitado.IdMpioContacto;
                    guardado.BarrioContacto = digitado.BarrioContacto;
                    guardado.VeredaContacto = digitado.VeredaContacto;
                    guardado.LocalidadContacto = digitado.LocalidadContacto;
                    guardado.DireccionContacto = digitado.DireccionContacto;
                    guardado.IndicativoInternacional = digitado.IndicativoInternacional;
                    guardado.Fijo = digitado.Fijo;
                    guardado.Celular = digitado.Celular;
                    guardado.CorreoElectronico = digitado.CorreoElectronico;
                    if (guardado.IdContacto > 0)
                    {
                        guardado.FecModifica = ahora;
                        guardado.UsrModifica = idUsuario;
                    }
                }
            }
        }

        /// <summary>Valores del contacto que se comparan para saber si cambió.</summary>
        private static object?[] ValoresContacto(DatosContacto c) =>
        [
            c.IdPaisContacto, c.IdDptoContacto, c.IdMpioContacto, c.BarrioContacto, c.VeredaContacto, c.LocalidadContacto,
            c.DireccionContacto, c.IndicativoInternacional, c.Fijo, c.Celular, c.CorreoElectronico
        ];

        /// <summary>
        /// Funcionario de la Sección 7 D.2: lo registra en RUMB.FUNCIONARIO (o actualiza su nombre) y devuelve su PER_ID,
        /// buscándolo en MI_PERSONAS por cédula o creándolo, para su fila de ROL_PERSONA_SOLICITUD.
        /// </summary>
        private async Task<long> RegistrarFuncionarioAsync(VerificacionTransmisionDto verificacion, ParametrosRumb parametros, long idUsuario, DateTime ahora)
        {
            var tipo = parametros.IdTipoDocumentoFuncionario;
            var documento = verificacion.NumDocFuncionario!.Trim();
            var nombre = Regex.Replace(verificacion.NomFuncionario!.Trim(), @"\s+", " ");

            var funcionario = await _repository.Funcionario.GetFuncionarioByDocAsync(tipo, documento, trackChanges: true);
            if (funcionario is null)
            {
                _repository.Funcionario.CreateFuncionario(new Funcionario
                {
                    IdVivanto = idUsuario,
                    IdTipoDoc = tipo,
                    NumDoc = documento,
                    NombresApellidos = nombre,
                    IndActivo = true,
                    FecCrea = ahora,
                    UsrCrea = idUsuario
                });
            }
            else if (funcionario.NombresApellidos != nombre)
            {
                funcionario.NombresApellidos = nombre;
                funcionario.FecModifica = ahora;
                funcionario.UsrModifica = idUsuario;
            }

            // Si la cédula tiene varios registros, se toma el del mismo nombre completo y, si ninguno coincide, el de menor PER_ID.
            var registros = (await _repository.MiPersona.GetMiPersonasByDocAsync(tipo, documento)).ToList();
            if (registros.Count > 0)
            {
                return (registros.FirstOrDefault(r => Normalizar(string.Join(" ", r.PerNombre1, r.PerNombre2, r.PerApellido1, r.PerApellido2)) == Normalizar(nombre))
                    ?? registros[0]).PerId;
            }

            var (nombre1, nombre2, apellido1, apellido2) = DividirNombre(nombre);
            return await _repository.MiPersona.CreateMiPersonaAsync(new MiPersona
            {
                PerTipodoc = tipo,
                PerDocumento = documento,
                PerNombre1 = Mayusculas(nombre1),
                PerNombre2 = Mayusculas(nombre2),
                PerApellido1 = Mayusculas(apellido1),
                PerApellido2 = Mayusculas(apellido2)
            }, parametros.SecuenciaPerId);
        }

        /// <summary>
        /// Reparte el nombre completo del funcionario (un solo campo en el formulario) en los cuatro de MI_PERSONAS:
        /// 2 palabras = nombre y apellido; 3 = nombre y dos apellidos; 4 o más = nombres y los dos últimos como apellidos.
        /// </summary>
        private static (string? Nombre1, string? Nombre2, string? Apellido1, string? Apellido2) DividirNombre(string nombre)
        {
            const int Maximo = 75;
            static string? Corto(string? valor) => valor is null ? null : valor.Length > Maximo ? valor[..Maximo] : valor;

            var partes = nombre.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return partes.Length switch
            {
                0 => (null, null, null, null),
                1 => (Corto(partes[0]), null, null, null),
                2 => (Corto(partes[0]), null, Corto(partes[1]), null),
                3 => (Corto(partes[0]), null, Corto(partes[1]), Corto(partes[2])),
                _ => (Corto(partes[0]), Corto(string.Join(' ', partes[1..^2])), Corto(partes[^2]), Corto(partes[^1]))
            };
        }

        /// <summary>MI_PERSONAS guarda los nombres en mayúsculas.</summary>
        private static string? Mayusculas(string? valor) =>
            string.IsNullOrWhiteSpace(valor) ? null : Regex.Replace(valor.Trim(), @"\s+", " ").ToUpperInvariant();

        /// <summary>Compara los cuatro nombres sin tildes, mayúsculas ni espacios de más.</summary>
        private static bool MismoNombre(MiPersona registro, PersonaTransmisionDto persona)
        {
            return Normalizar(registro.PerNombre1) == Normalizar(persona.PrimerNombre)
                && Normalizar(registro.PerNombre2) == Normalizar(persona.SegundoNombre)
                && Normalizar(registro.PerApellido1) == Normalizar(persona.PrimerApellido)
                && Normalizar(registro.PerApellido2) == Normalizar(persona.SegundoApellido);
        }

        /// <summary>Mayúsculas, sin tildes y sin espacios de más.</summary>
        private static string Normalizar(string? valor)
        {
            var texto = Regex.Replace((valor ?? string.Empty).Trim(), @"\s+", " ").ToUpperInvariant().Normalize(NormalizationForm.FormD);
            return new string(texto.Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark).ToArray());
        }

        /// <summary>
        /// Cada pregunta debe existir, estar activa, no ser un título y pertenecer a uno de los bloques de su tabla.
        /// </summary>
        private static void ValidarRespuestas(
            IEnumerable<RespuestaTransmisionDto> respuestas,
            HashSet<long> bloques,
            long[] permitidas,
            IReadOnlyDictionary<long, Pregunta> preguntas,
            string nombre,
            List<string> errores)
        {
            var vistas = new HashSet<long>();
            foreach (var respuesta in respuestas)
            {
                var idPregunta = respuesta.IdPregunta!.Value;
                var idRespuesta = respuesta.IdRespuesta!.Value;

                if (!preguntas.TryGetValue(idPregunta, out var pregunta) || !pregunta.IndActivo)
                    errores.Add($"{nombre}: la pregunta {idPregunta} no existe o está inactiva.");
                else if (pregunta.IdPadre == pregunta.IdPregunta || pregunta.Prefijo is not null)
                    errores.Add($"{nombre}: {idPregunta} es un título de bloque, no una pregunta.");
                else if (!bloques.Contains(Bloque(pregunta, preguntas)))
                    errores.Add($"{nombre}: la pregunta {idPregunta} no pertenece a esta sección.");

                if (idRespuesta <= 0 || !permitidas.Contains(idRespuesta))
                    errores.Add($"{nombre}: la respuesta {idRespuesta} no es válida para la pregunta {idPregunta}.");

                if (!vistas.Add(idPregunta))
                    errores.Add($"{nombre}: la pregunta {idPregunta} está repetida.");
            }
        }

        /// <summary>Sube por ID_PADRE hasta la fila de bloque (la que se referencia a sí misma).</summary>
        private static long Bloque(Pregunta pregunta, IReadOnlyDictionary<long, Pregunta> preguntas)
        {
            var actual = pregunta;
            for (var i = 0; i < 10; i++)
            {
                if (actual.IdPadre == actual.IdPregunta)
                    return actual.IdPregunta;
                if (!preguntas.TryGetValue(actual.IdPadre, out var padre))
                    return -1;
                actual = padre;
            }
            return -1;
        }

        // ------------------------------------------------------------------ Archivos

        private string Escribir(ArchivoValido archivo, string numero, string carpeta, List<string> escritos)
        {
            var ruta = $"solicitudes/{numero}/{carpeta}/{Guid.NewGuid():N}{Path.GetExtension(archivo.Nombre).ToLowerInvariant()}";
            using var contenido = new MemoryStream(archivo.Contenido);
            _repository.File.SaveFile(contenido, ruta);
            escritos.Add(ruta);
            return ruta;
        }

        private void BorrarArchivos(IEnumerable<string> rutas)
        {
            foreach (var ruta in rutas)
            {
                try
                {
                    _repository.File.DeleteFile(ruta);
                }
                catch (Exception ex)
                {
                    _logger.LogError($"No se pudo borrar el archivo {ruta} de una transmisión fallida: {ex.Message}", ex);
                }
            }
        }

        // ------------------------------------------------------------------ Utilidades

        private static RespuestaDto Invalida(List<string> errores) =>
            CrearRespuesta(errores, 422, true, "La solicitud tiene datos inválidos y no se transmitió.");

        private static RespuestaDto YaTransmitida(string? numero) =>
            CrearRespuesta(null, 409, true, numero is null
                ? "Ya existe una solicitud con el mismo número: esta solicitud ya fue transmitida."
                : $"Ya existe la solicitud {numero}: esta solicitud ya fue transmitida en este minuto.");

        /// <summary>ORA-00001 sobre SOLICITUD_NUM_FUD_UN: otra transmisión ganó la carrera por el mismo número.</summary>
        private static bool EsNumeroRepetido(Exception ex)
        {
            for (var actual = ex; actual is not null; actual = actual.InnerException)
            {
                if (actual.Message.Contains("ORA-00001", StringComparison.Ordinal) && actual.Message.Contains("SOLICITUD_NUM_FUD_UN", StringComparison.Ordinal))
                    return true;
            }
            return false;
        }

        private sealed record ArchivoValido(string Nombre, string TipoContenido, byte[] Contenido);
    }
}
