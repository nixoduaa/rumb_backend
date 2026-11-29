using Entities.Models.MujeresBuscadoras;
using Microsoft.EntityFrameworkCore;

namespace Repository.MujeresBuscadoras;

/// <summary>
/// Tablas de borradores de solicitudes (en Oracle se llaman JSON_BORRADOR y JSON_BORRADOR_ARCHIVO). Se mantienen en un archivo aparte para que no se pierdan
/// si se vuelve a generar el contexto de RUMB.
/// </summary>
public partial class RepositoryMujeresBuscadorasContext
{
    public virtual DbSet<SolicitudBorrador> SolicitudesBorrador { get; set; }

    public virtual DbSet<SolicitudBorradorArchivo> SolicitudBorradorArchivos { get; set; }

    private static void ConfigurarBorradores(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SolicitudBorrador>(entity =>
        {
            entity.HasKey(e => e.IdBorrador).HasName("SOLICITUD_BORRADOR_PK");

            entity.ToTable("JSON_BORRADOR", "RUMB");

            entity.HasIndex(e => new { e.UsrCrea, e.FecVence }, "SOL_BORRADOR_USR_VENCE_IDX");
            entity.HasIndex(e => e.FecVence, "SOL_BORRADOR_VENCE_IDX");

            entity.Property(e => e.IdBorrador)
                .ValueGeneratedOnAdd()
                .HasPrecision(18)
                .HasColumnName("ID_BORRADOR");
            entity.Property(e => e.DatosJson)
                .HasColumnType("BLOB")
                .HasColumnName("DATOS_JSON");
            entity.Property(e => e.VersionFila)
                .HasPrecision(10)
                .IsConcurrencyToken()
                .HasColumnName("VERSION_FILA");
            entity.Property(e => e.NumDocumento)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NUM_DOCUMENTO");
            entity.Property(e => e.NombreSolicitante)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("NOMBRE_SOLICITANTE");
            entity.Property(e => e.NombreBusqueda)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("NOMBRE_BUSQUEDA");
            entity.Property(e => e.FecVence)
                .HasPrecision(6)
                .HasColumnName("FEC_VENCE");
            entity.Property(e => e.UsrCrea)
                .HasPrecision(18)
                .HasColumnName("USR_CREA");
            entity.Property(e => e.FecCrea)
                .HasPrecision(6)
                .HasColumnName("FEC_CREA");
            entity.Property(e => e.UsrModifica)
                .HasPrecision(18)
                .HasColumnName("USR_MODIFICA");
            entity.Property(e => e.FecModifica)
                .HasPrecision(6)
                .HasColumnName("FEC_MODIFICA");
        });

        modelBuilder.Entity<SolicitudBorradorArchivo>(entity =>
        {
            entity.HasKey(e => e.IdArchivo).HasName("SOLICITUD_BORRADOR_ARCHIVO_PK");

            entity.ToTable("JSON_BORRADOR_ARCHIVO", "RUMB");

            entity.HasIndex(e => e.IdBorrador, "BORRADOR_ARCHIVO_BORRADOR_IDX");

            entity.Property(e => e.IdArchivo)
                .ValueGeneratedOnAdd()
                .HasPrecision(18)
                .HasColumnName("ID_ARCHIVO");
            entity.Property(e => e.IdBorrador)
                .HasPrecision(18)
                .HasColumnName("ID_BORRADOR");
            entity.Property(e => e.Campo)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CAMPO");
            entity.Property(e => e.NombreArchivo)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("NOMBRE_ARCHIVO");
            entity.Property(e => e.TipoContenido)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("TIPO_CONTENIDO");
            entity.Property(e => e.TamanoBytes)
                .HasPrecision(10)
                .HasColumnName("TAMANO_BYTES");
            entity.Property(e => e.Contenido)
                .HasColumnType("BLOB")
                .HasColumnName("CONTENIDO");
            entity.Property(e => e.UsrCrea)
                .HasPrecision(18)
                .HasColumnName("USR_CREA");
            entity.Property(e => e.FecCrea)
                .HasPrecision(6)
                .HasColumnName("FEC_CREA");

            entity.HasOne(d => d.IdBorradorNavigation)
                .WithMany(p => p.Archivos)
                .HasForeignKey(d => d.IdBorrador)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("BORRADOR_ARCHIVO_BORRADOR_FK");
        });
    }
}
