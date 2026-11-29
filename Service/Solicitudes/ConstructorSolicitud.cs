using Entities.Models.MujeresBuscadoras;
using Shared.DataTransferObjects.Solicitudes.Transmision;
using Shared.Transversal;

namespace Service.Solicitudes
{
    /// <summary>
    /// Arma el grafo de entidades de una solicitud transmitida. EF lo inserta completo con un solo SaveChanges,
    /// en el orden que exigen las FK. Las respuestas de las Secciones 4 y 5 cuelgan de la persona afectada de la solicitante.
    /// El funcionario de la Sección 7 D.2 entra a ROL_PERSONA_SOLICITUD con su PER_ID (<paramref name="perIdFuncionario"/>)
    /// y el rol funcionario, para que su firma tenga fila de persona.
    /// </summary>
    internal sealed class ConstructorSolicitud(
        TransmisionSolicitudDto datos,
        ParametrosRumb parametros,
        long idUsuario,
        DateTime ahora,
        string numero,
        long perIdFuncionario)
    {
        private readonly Dictionary<string, PersonaAfectada> _personasAfectadas = new(StringComparer.Ordinal);
        private readonly Dictionary<(string, long), RolPersonaSolicitud> _roles = [];
        private RolPersonaSolicitud _rolFuncionario = null!;

        /// <summary>
        /// Fila de ROL_PERSONA_SOLICITUD de quien firma: la de la persona con ese rol o, sin persona, la del funcionario.
        /// </summary>
        public RolPersonaSolicitud Firmante(string? clavePersona, long idRol) =>
            clavePersona is null ? _rolFuncionario : _roles[(clavePersona, idRol)];

        /// <summary>
        /// Contactos digitados en la solicitud. No cuelgan de ella (DATOS_CONTACTO no tiene ID_SOLICITUD): son de la persona,
        /// y TransmisionService los crea o actualiza (uno por PER_ID y tipo de contacto).
        /// </summary>
        public List<DatosContacto> Contactos { get; } = [];

        public Solicitud Construir()
        {
            var d = datos.Solicitud!;
            var solicitud = new Solicitud
            {
                IdTipoSolicitud = datos.IdTipoSolicitud!.Value,
                NumFud = numero,
                CodigoValidacion = numero,
                IdPaisDeclara = d.IdPais!.Value,
                IdDptoDeclara = d.IdDepartamento!.Value,
                IdMpioDeclara = d.IdMunicipio!.Value,
                IdEntidadAtiende = d.IdEntidadAtiende!.Value,
                IdConsulado = d.IdConsulado,
                FecDeclara = d.FechaDeclara!.Value.Date,
                IndInterprete = d.IndInterprete,
                IdTipoInterprete = d.IdTipoInterprete,
                OtroInterprete = Texto(d.OtroInterprete),
                IdTipoApoyo = d.IdTipoApoyo,
                InstAutoridadCompetente = Texto(d.InstAutoridadCompetente),
                IndAutSms = d.IndAutSms,
                IndAutoCorreo = d.IndAutoCorreo,
                IndMsvTelefonoFijo = d.IndMsvTelefonoFijo,
                IndAutNotifElec = d.IndAutNotifElec,
                IndAutUsoDatos = d.IndAutUsoDatos,
                IndActivo = true,
                FecCrea = ahora,
                UsrCrea = idUsuario
            };

            AgregarPersonas(solicitud);
            AgregarFuncionario(solicitud);
            AgregarDesaparecidas();
            AgregarSeccionesCuatroYCinco();
            AgregarVerificacion(solicitud);

            // Dos estados paralelos: el de la solicitud (Trasmitida) y el de Valoración y Devoluciones (Sin valorador).
            foreach (var idEstado in new[] { parametros.IdEstadoTransmitida, parametros.IdEstadoSinValorador })
            {
                solicitud.EstadoSolicitudes.Add(new EstadoSolicitud
                {
                    IdEstado = idEstado,
                    FecEstado = ahora,
                    IndActivo = true,
                    FecCrea = ahora,
                    UsrCrea = idUsuario
                });
            }

            return solicitud;
        }

        private void AgregarPersonas(Solicitud solicitud)
        {
            var consecutivo = 0;
            foreach (var persona in datos.Personas)
            {
                var perId = persona.PerId!.Value;
                var c = persona.Caracterizacion;
                if (c is not null)
                {
                    consecutivo++;
                    var afectada = new PersonaAfectada
                    {
                        PerId = perId,
                        IdPaisNacionalidad = persona.IdPaisNacionalidad,
                        IndActivo = true,
                        FecCrea = ahora,
                        UsrCrea = idUsuario,
                        CaractDif = new CaractDif
                        {
                            NumConsecPersona = persona.NumConsecutivo ?? consecutivo,
                            IdRelacionPersona = c.IdRelacionPersona!.Value,
                            IdSexo = c.IdSexo!.Value,
                            IdOrientacionSexual = c.IdOrientacionSexual!.Value,
                            IdIdentidadGenero = c.IdIdentidadGenero!.Value,
                            IndCampesino = c.IndCampesino,
                            IndCabezaFamilia = c.IndCabezaFamilia,
                            IndGestanteLactante = c.IndGestanteLactante,
                            DescActividadOtra = Texto(c.DescActividadOtra),
                            IndPersonaCuidadora = c.IndPersonaCuidadora,
                            DescRolOtro = Texto(c.DescRolOtro),
                            IdRegimenEsp = c.IdRegimenEsp,
                            IndPersonaDesaparecida = c.IndPersonaDesaparecida,
                            IdPertenenciaEtnica = c.IdPertenenciaEtnica!.Value,
                            NomConseOrganiComuni = Texto(c.NomConseOrganiComuni),
                            NomKumpaniaVitsa = Texto(c.NomKumpaniaVitsa),
                            NomPuebloResguardo = Texto(c.NomPuebloResguardo),
                            NomIdentitario = Texto(persona.NombreIdentitario),
                            IndActivo = true,
                            FecCrea = ahora,
                            UsrCrea = idUsuario,
                            CaractDiscapacidades = c.Discapacidades.Distinct().Select(id => new CaractDiscapacidad
                            {
                                IdDiscapacidad = id,
                                IndActivo = true,
                                FecCrea = ahora,
                                UsrCrea = idUsuario
                            }).ToList(),
                            CaractActividadesLabor = c.ActividadesLabor.Distinct().Select(id => new CaractActividadLabor
                            {
                                IdActividadLabor = id,
                                IndActivo = true,
                                FecCrea = ahora,
                                UsrCrea = idUsuario
                            }).ToList(),
                            CaractRolesComunidad = c.RolesComunidad.Distinct().Select(id => new CaractRolComunidad
                            {
                                IdRolComunidad = id,
                                IndActivo = true,
                                FecCrea = ahora,
                                UsrCrea = idUsuario
                            }).ToList()
                        }
                    };
                    solicitud.PersonaAfectadas.Add(afectada);
                    _personasAfectadas[persona.Clave!] = afectada;
                }

                foreach (var idRol in persona.IdsRol.Distinct())
                {
                    var rol = new RolPersonaSolicitud
                    {
                        PerId = perId,
                        IdRolPersona = idRol,
                        IndActivo = true,
                        FecCrea = ahora,
                        UsrCrea = idUsuario
                    };
                    solicitud.RolPersonaSolicitudes.Add(rol);
                    _roles[(persona.Clave!, idRol)] = rol;
                }

                foreach (var contacto in persona.Contactos)
                {
                    Contactos.Add(new DatosContacto
                    {
                        PerId = perId,
                        IdTipoContacto = contacto.IdTipoContacto,
                        IdPaisContacto = contacto.IdPais,
                        IdDptoContacto = contacto.IdDepartamento,
                        IdMpioContacto = contacto.IdMunicipio,
                        BarrioContacto = Texto(contacto.Barrio),
                        VeredaContacto = Texto(contacto.Vereda),
                        LocalidadContacto = Texto(contacto.Localidad),
                        DireccionContacto = Texto(contacto.Direccion),
                        IndicativoInternacional = Texto(contacto.IndicativoInternacional),
                        Fijo = Texto(contacto.Fijo),
                        Celular = Texto(contacto.Celular),
                        CorreoElectronico = Texto(contacto.Correo),
                        IndActivo = true,
                        FecCrea = ahora,
                        UsrCrea = idUsuario
                    });
                }
            }
        }

        private void AgregarFuncionario(Solicitud solicitud)
        {
            _rolFuncionario = new RolPersonaSolicitud
            {
                PerId = perIdFuncionario,
                IdRolPersona = parametros.IdRolFuncionario,
                IndActivo = true,
                FecCrea = ahora,
                UsrCrea = idUsuario
            };
            solicitud.RolPersonaSolicitudes.Add(_rolFuncionario);
        }

        private void AgregarDesaparecidas()
        {
            foreach (var desaparecida in datos.Desaparecidas)
            {
                var afectada = _personasAfectadas[desaparecida.ClavePersona!];
                afectada.LugarOcurrencia = new LugarOcurrencia
                {
                    IdTipoTerritorio = desaparecida.IdTipoTerritorio,
                    IdPaisDesaparece = desaparecida.IdPais,
                    IdDptoDesaparece = desaparecida.IdDepartamento,
                    IdMpioCiudadDesaparece = desaparecida.IdMunicipio,
                    IndActivo = true,
                    FecCrea = ahora,
                    UsrCrea = idUsuario
                };
                foreach (var r in desaparecida.Respuestas)
                {
                    afectada.EstadoActuales.Add(new EstadoActual
                    {
                        IdPregunta = r.IdPregunta!.Value,
                        IndRespuesta = r.IdRespuesta!.Value,
                        IndActivo = true,
                        FecCrea = ahora,
                        UsrCrea = idUsuario
                    });
                }
            }
        }

        private void AgregarSeccionesCuatroYCinco()
        {
            var solicitante = _personasAfectadas[datos.Personas.Single(p => p.EsSolicitante).Clave!];
            var l = datos.LaboresBusqueda!;
            solicitante.LaboresBusqueda = new LaboresBusqueda
            {
                IndContinuaBusqueda = l.IndContinuaBusqueda,
                FecInicioBusqueda = l.FecInicioBusqueda?.Date,
                IdPaisInicio = l.IdPaisInicio,
                IdDptoInicio = l.IdDptoInicio,
                IdMpioInicio = l.IdMpioInicio,
                IndPerteneceOrganizacion = l.IndPerteneceOrganizacion,
                NomOrganizacionPertenece = Texto(l.NomOrganizacionPertenece),
                IndAcompanadaBusqueda = l.IndAcompanadaBusqueda,
                NomOrganizacionAcompana = Texto(l.NomOrganizacionAcompana),
                IndActivo = true,
                FecCrea = ahora,
                UsrCrea = idUsuario,
                LaboresBusquedaResps = l.Respuestas.Select(r => new LaboresBusquedaResp
                {
                    IdPregunta = r.IdPregunta!.Value,
                    IndRespuesta = r.IdRespuesta!.Value,
                    DescRespuesta = Texto(r.Descripcion),
                    IndActivo = true,
                    FecCrea = ahora,
                    UsrCrea = idUsuario
                }).ToList()
            };

            var v = datos.Violencias!;
            solicitante.ViolenciaSobreviniente = new ViolenciaSobreviniente
            {
                NomEntidadAcudio = Texto(v.NomEntidadAcudio),
                IndActivo = true,
                FecCrea = ahora,
                UsrCrea = idUsuario,
                ViolenciaSobrevinienteResps = v.Respuestas.Select(r => new ViolenciaSobrevinienteResp
                {
                    IdPregunta = r.IdPregunta!.Value,
                    IndRespuesta = r.IdRespuesta!.Value,
                    DescRespuesta = Texto(r.Descripcion),
                    IndActivo = true,
                    FecCrea = ahora,
                    UsrCrea = idUsuario
                }).ToList()
            };

            foreach (var r in datos.Danos)
            {
                solicitante.DanosPercibidos.Add(new DanosPercibidos
                {
                    IdPregunta = r.IdPregunta!.Value,
                    IndRespuesta = r.IdRespuesta!.Value,
                    DescRespuesta = Texto(r.Descripcion),
                    IndActivo = true,
                    FecCrea = ahora,
                    UsrCrea = idUsuario
                });
            }
        }

        private void AgregarVerificacion(Solicitud solicitud)
        {
            var texto = Texto(datos.InformacionComplementaria);
            if (texto is not null)
            {
                solicitud.InfComplementaria = new InfComplementaria
                {
                    DescComplementaria = texto,
                    IndActivo = true,
                    FecCrea = ahora,
                    UsrCrea = idUsuario
                };
            }

            var v = datos.Verificacion!;
            solicitud.VerificaProced = new VerificaProced
            {
                IndEnmendarCorreg = v.IndEnmendarCorreg,
                DescEnmendarCorrige = Texto(v.DescEnmendarCorrige),
                IndAgregaComplement = v.IndAgregaComplement,
                DescAgregaComplement = Texto(v.DescAgregaComplement),
                CntDocsAportados = v.CntDocsAportados,
                CntSoportes = v.CntSoportes,
                DescSoportes = Texto(v.DescSoportes),
                CntTotalFolios = v.CntTotalFolios,
                CargoFuncionario = Texto(v.CargoFuncionario),
                IndLeyoSolicitud = v.IndLeyoSolicitud,
                IndIncluyoCorrec = v.IndIncluyoCorrec,
                IndOrientaTramite = v.IndOrientaTramite,
                IndDeclSabeFirmar = v.IndDeclSabeFirmar,
                IndActivo = true,
                FecCrea = ahora,
                UsrCrea = idUsuario
            };
        }

        private static string? Texto(string? valor) => string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
    }
}
