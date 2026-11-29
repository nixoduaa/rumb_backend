using System.Data;
using System.Text.RegularExpressions;
using Contracts.MujeresBuscadoras;
using Entities.Models.MujeresBuscadoras;
using Microsoft.EntityFrameworkCore;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;

namespace Repository.MujeresBuscadoras
{
    internal class MiPersonaRepository(RepositoryMujeresBuscadorasContext repositoryContext)
        : RepositoryMujeresBuscadorasBase<MiPersona>(repositoryContext), IMiPersonaRepository
    {
        /// <summary>
        /// MI_PERSONAS tiene decenas de millones de filas: la consulta compara las columnas sin funciones
        /// para que Oracle pueda usar sus índices, y limita el resultado.
        /// </summary>
        public async Task<IEnumerable<MiPersona>> GetMiPersonasByDocAsync(long idTipoDoc, string numDoc)
        {
            return await FindByCondition(p => p.PerDocumento == numDoc && p.PerTipodoc == idTipoDoc, trackChanges: false)
                .OrderBy(p => p.PerId)
                .Take(10)
                .ToListAsync();
        }

        /// <summary>
        /// Busca por la llave primaria (PK_PER_PER_ID): una sola consulta IN con los PER_ID de la solicitud.
        /// </summary>
        public async Task<Dictionary<long, string?>> GetDocumentosAsync(IReadOnlyCollection<long> perIds)
        {
            if (perIds.Count == 0)
                return [];

            return await FindByCondition(p => perIds.Contains(p.PerId), trackChanges: false)
                .Select(p => new { p.PerId, p.PerDocumento })
                .ToDictionaryAsync(p => p.PerId, p => p.PerDocumento);
        }

        /// <summary>
        /// Busca por la llave primaria (PK_PER_PER_ID): una sola consulta IN con los PER_ID de la solicitud.
        /// </summary>
        public async Task<IEnumerable<MiPersona>> GetPersonasAsync(IReadOnlyCollection<long> perIds)
        {
            if (perIds.Count == 0)
                return [];

            return await FindByCondition(p => perIds.Contains(p.PerId), trackChanges: false).ToListAsync();
        }

        /// <summary>Nombre de secuencia válido (con o sin esquema): se concatena en el SQL, nunca llega del usuario.</summary>
        private static readonly Regex NombreSecuencia = new(@"^[A-Za-z][A-Za-z0-9_$#]{0,127}(\.[A-Za-z][A-Za-z0-9_$#]{0,127})?$");

        public async Task<long> CreateMiPersonaAsync(MiPersona persona, string? secuenciaPerId)
        {
            var conSecuencia = !string.IsNullOrWhiteSpace(secuenciaPerId);
            if (conSecuencia && !NombreSecuencia.IsMatch(secuenciaPerId!))
                throw new InvalidOperationException($"ParametrosRumb:SecuenciaPerId no es un nombre de secuencia válido: {secuenciaPerId}.");

            // RETURNING trae el PER_ID que puso la secuencia o el trigger. Los parámetros van en el orden del SQL.
            var sql = $"""
                BEGIN
                  INSERT INTO RUV_TRANSVERSALES.MI_PERSONAS
                    ({(conSecuencia ? "PER_ID, " : "")}PER_TIPODOC, PER_DOCUMENTO, PER_NOMBRE1, PER_NOMBRE2, PER_APELLIDO1, PER_APELLIDO2, PER_FCH_NACIMIENTO)
                  VALUES
                    ({(conSecuencia ? secuenciaPerId + ".NEXTVAL, " : "")}:tipo, :documento, :nombre1, :nombre2, :apellido1, :apellido2, :nacimiento)
                  RETURNING PER_ID INTO :perId;
                END;
                """;

            static OracleParameter Entrada(string nombre, OracleDbType tipo, object? valor) =>
                new(nombre, tipo) { Value = valor ?? DBNull.Value };

            var perId = new OracleParameter("perId", OracleDbType.Int64) { Direction = ParameterDirection.Output };
            await RepositoryContext.Database.ExecuteSqlRawAsync(sql,
                Entrada("tipo", OracleDbType.Int64, persona.PerTipodoc),
                Entrada("documento", OracleDbType.Varchar2, persona.PerDocumento),
                Entrada("nombre1", OracleDbType.Varchar2, persona.PerNombre1),
                Entrada("nombre2", OracleDbType.Varchar2, persona.PerNombre2),
                Entrada("apellido1", OracleDbType.Varchar2, persona.PerApellido1),
                Entrada("apellido2", OracleDbType.Varchar2, persona.PerApellido2),
                Entrada("nacimiento", OracleDbType.Date, persona.PerFchNacimiento),
                perId);

            return ((OracleDecimal)perId.Value).ToInt64();
        }

        public async Task<bool> CompletarFechaNacimientoAsync(long perId, DateTime fechaNacimiento)
        {
            const string sql = """
                UPDATE RUV_TRANSVERSALES.MI_PERSONAS
                   SET PER_FCH_NACIMIENTO = :nacimiento
                 WHERE PER_ID = :perId
                   AND PER_FCH_NACIMIENTO IS NULL
                """;
            var filas = await RepositoryContext.Database.ExecuteSqlRawAsync(sql,
                new OracleParameter("nacimiento", OracleDbType.Date) { Value = fechaNacimiento.Date },
                new OracleParameter("perId", OracleDbType.Int64) { Value = perId });
            return filas > 0;
        }
    }
}
