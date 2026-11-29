using Contracts.MujeresBuscadoras;
using Entities.Models.MujeresBuscadoras;
using Microsoft.EntityFrameworkCore;
using Repository.Extensions;
using Shared.DataTransferObjects;
using Shared.DataTransferObjects.Solicitudes;
using Shared.Transversal;

namespace Repository.MujeresBuscadoras
{
    internal class SolicitudRepository(RepositoryMujeresBuscadorasContext repositoryContext)
        : RepositoryMujeresBuscadorasBase<Solicitud>(repositoryContext), ISolicitudRepository
    {
        public void CreateSolicitud(Solicitud solicitud) => Create(solicitud);

        public async Task<bool> ExisteNumeroAsync(string numFud) =>
            await FindByCondition(s => s.NumFud == numFud, trackChanges: false).AnyAsync();

        public async Task<Solicitud?> GetSolicitudAsync(long idSolicitud, bool trackChanges) =>
            await FindByCondition(s => s.IdSolicitud == idSolicitud && s.IndActivo, trackChanges).AsSplitQuery()
                .Include(s => s.PersonaAfectadas.Where(p => p.IndActivo)).ThenInclude(p => p.CaractDif!).ThenInclude(c => c.CaractDiscapacidades.Where(d => d.IndActivo))
                .Include(s => s.PersonaAfectadas.Where(p => p.IndActivo)).ThenInclude(p => p.CaractDif!).ThenInclude(c => c.CaractActividadesLabor.Where(a => a.IndActivo))
                .Include(s => s.PersonaAfectadas.Where(p => p.IndActivo)).ThenInclude(p => p.CaractDif!).ThenInclude(c => c.CaractRolesComunidad.Where(r => r.IndActivo))
                .Include(s => s.PersonaAfectadas.Where(p => p.IndActivo)).ThenInclude(p => p.LugarOcurrencia)
                .Include(s => s.PersonaAfectadas.Where(p => p.IndActivo)).ThenInclude(p => p.EstadoActuales.Where(e => e.IndActivo))
                .Include(s => s.PersonaAfectadas.Where(p => p.IndActivo)).ThenInclude(p => p.LaboresBusqueda!).ThenInclude(l => l.LaboresBusquedaResps.Where(r => r.IndActivo))
                .Include(s => s.PersonaAfectadas.Where(p => p.IndActivo)).ThenInclude(p => p.ViolenciaSobreviniente!).ThenInclude(v => v.ViolenciaSobrevinienteResps.Where(r => r.IndActivo))
                .Include(s => s.PersonaAfectadas.Where(p => p.IndActivo)).ThenInclude(p => p.DanosPercibidos.Where(d => d.IndActivo))
                .Include(s => s.RolPersonaSolicitudes.Where(r => r.IndActivo)).ThenInclude(r => r.AutenticacionSolicitudes.Where(a => a.IndActivo))
                .Include(s => s.InfComplementaria)
                .Include(s => s.VerificaProced)
                .Include(s => s.DocumentoAportados.Where(d => d.IndActivo))
                .Include(s => s.EstadoSolicitudes.Where(e => e.IndActivo))
                .FirstOrDefaultAsync();

        public async Task<PaginacionResultadoDto<SolicitudBandejaDto>> GetSolicitudesByFiltroAsync(SolicitudFiltroDto filtro, ParametrosRumb parametros)
        {
            var query = ConsultaBandeja(parametros);

            if (!string.IsNullOrWhiteSpace(filtro.Numero))
            {
                // NUM_FUD se guarda sin guiones: se comparan solo los dígitos del número escrito.
                // Sin dígitos no hay número que coincida, como en la bandeja de borradores.
                var digitos = new string(filtro.Numero.Where(char.IsAsciiDigit).ToArray());
                query = digitos.Length > 0
                    ? query.Where(s => s.NumeroSolicitud.Contains(digitos))
                    : query.Where(s => s.IdSolicitud == -1);
            }

            if (!string.IsNullOrWhiteSpace(filtro.Documento))
            {
                // El documento se compara solo por sus dígitos, como en la bandeja de borradores.
                var digitos = new string(filtro.Documento.Where(char.IsDigit).ToArray());
                if (digitos.Length > 0)
                    query = query.Where(s => s.NumeroDocumento != null && s.NumeroDocumento.Contains(digitos));
            }

            var nombre = FormatoTexto.NormalizarBusqueda(filtro.Nombre);
            if (nombre is not null)
            {
                // MI_PERSONAS guarda los nombres en mayúsculas: cada palabra se busca sin tildes y tal como se escribió.
                var sinTildes = nombre.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                var escritas = filtro.Nombre!.Trim().ToUpperInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                foreach (var (palabra, escrita) in sinTildes.Zip(escritas))
                {
                    query = query.Where(s =>
                        (s.PrimerNombre + " " + s.SegundoNombre + " " + s.PrimerApellido + " " + s.SegundoApellido).ToUpper().Contains(palabra)
                        || (s.PrimerNombre + " " + s.SegundoNombre + " " + s.PrimerApellido + " " + s.SegundoApellido).ToUpper().Contains(escrita));
                }
            }

            if (filtro.IdEstado is long idEstado)
                query = query.Where(s => s.IdEstado == idEstado);

            if (filtro.IdEstadoValoracion is long idEstadoValoracion)
                query = query.Where(s => s.IdEstadoValoracion == idEstadoValoracion);

            if (filtro.EnValoracion == true)
                query = query.Where(s => s.IdEstadoValoracion != null);

            return await query
                .OrderByDescending(s => s.FechaTransmision)
                .ThenByDescending(s => s.IdSolicitud)
                .ToPaginadoAsync(filtro.PaginaActual, filtro.TamanoPagina);
        }

        public async Task<DocumentoAportado?> GetDocumentoAportadoAsync(long idSolicitud, long idDocumento) =>
            await RepositoryContext.DocumentoAportados.AsNoTracking()
                .FirstOrDefaultAsync(d => d.IdDocumentoAportado == idDocumento && d.IdSolicitud == idSolicitud && d.IndActivo);

        public async Task<AutenticacionSolicitud?> GetAutenticacionAsync(long idSolicitud, long idAutenticacion) =>
            await RepositoryContext.AutenticacionSolicitudes.AsNoTracking()
                .FirstOrDefaultAsync(a => a.IdAutenticacion == idAutenticacion && a.IndActivo
                    && a.IdPersonaSolicitudNavigation != null && a.IdPersonaSolicitudNavigation.IdSolicitud == idSolicitud);

        /// <summary>
        /// Filas de la bandeja: solicitudes activas con la solicitante (su rol declarante y sus datos en MI_PERSONAS
        /// por PER_ID), los dos estados vigentes (solicitud y valoración) y el funcionario de la Sección 7 (su fila de
        /// ROL_PERSONA_SOLICITUD con el rol funcionario, su documento en MI_PERSONAS y su nombre en FUNCIONARIO).
        /// </summary>
        private IQueryable<SolicitudBandejaDto> ConsultaBandeja(ParametrosRumb parametros)
        {
            var idRolDeclarante = parametros.IdRolDeclarante;
            var idRolFuncionario = parametros.IdRolFuncionario;
            var estadosSolicitud = parametros.EstadosSolicitud;
            var estadosValoracion = parametros.EstadosValoracion;
            var roles = RepositoryContext.RolPersonaSolicitudes
                .Where(r => r.IdRolPersona == idRolDeclarante && r.IndActivo);

            return
                from solicitud in FindByCondition(s => s.IndActivo, trackChanges: false)
                join rol in roles on solicitud.IdSolicitud equals rol.IdSolicitud into rolesSolicitud
                from rol in rolesSolicitud.DefaultIfEmpty()
                join persona in RepositoryContext.MiPersonas on rol.PerId equals persona.PerId into personas
                from persona in personas.DefaultIfEmpty()
                select new SolicitudBandejaDto
                {
                    IdSolicitud = solicitud.IdSolicitud,
                    NumeroSolicitud = solicitud.NumFud,
                    FechaDeclaracion = solicitud.FecDeclara,
                    FechaTransmision = solicitud.FecCrea,
                    IdEntidadAtiende = solicitud.IdEntidadAtiende,
                    IdTipoDocumento = persona.PerTipodoc,
                    NumeroDocumento = persona.PerDocumento,
                    PrimerNombre = persona.PerNombre1,
                    SegundoNombre = persona.PerNombre2,
                    PrimerApellido = persona.PerApellido1,
                    SegundoApellido = persona.PerApellido2,
                    UsrCrea = solicitud.UsrCrea,
                    IdEstado = RepositoryContext.EstadoSolicitudes
                        .Where(e => e.IdSolicitud == solicitud.IdSolicitud && e.IndActivo && estadosSolicitud.Contains(e.IdEstado))
                        .OrderByDescending(e => e.FecEstado)
                        .ThenByDescending(e => e.IdEstadoSolicitud)
                        .Select(e => (long?)e.IdEstado)
                        .FirstOrDefault(),
                    IdEstadoValoracion = RepositoryContext.EstadoSolicitudes
                        .Where(e => e.IdSolicitud == solicitud.IdSolicitud && e.IndActivo && estadosValoracion.Contains(e.IdEstado))
                        .OrderByDescending(e => e.FecEstado)
                        .ThenByDescending(e => e.IdEstadoSolicitud)
                        .Select(e => (long?)e.IdEstado)
                        .FirstOrDefault(),
                    NombreFuncionario = (
                        from rolFuncionario in RepositoryContext.RolPersonaSolicitudes
                        where rolFuncionario.IdSolicitud == solicitud.IdSolicitud && rolFuncionario.IdRolPersona == idRolFuncionario && rolFuncionario.IndActivo
                        join maestro in RepositoryContext.MiPersonas on rolFuncionario.PerId equals maestro.PerId
                        join funcionario in RepositoryContext.Funcionarios
                            on new { Tipo = maestro.PerTipodoc, Documento = maestro.PerDocumento }
                            equals new { Tipo = (long?)funcionario.IdTipoDoc, Documento = (string?)funcionario.NumDoc }
                        select funcionario.NombresApellidos).FirstOrDefault()
                };
        }
    }
}
