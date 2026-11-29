using Entities.Models.MujeresBuscadoras;
using Microsoft.EntityFrameworkCore;

namespace Repository.MujeresBuscadoras;

/// <summary>
/// Tablas de otros esquemas que RUMB consulta en el mismo servicio de Oracle.
/// Se mantienen en un archivo aparte para que no se pierdan si se vuelve a generar el contexto de RUMB.
/// </summary>
public partial class RepositoryMujeresBuscadorasContext
{
    public virtual DbSet<MiPersona> MiPersonas { get; set; }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        ConfigurarBorradores(modelBuilder);
        ConfigurarConsulados(modelBuilder);
        ConfigurarCaracterizacion(modelBuilder);
        ConfigurarFuncionarios(modelBuilder);

        modelBuilder.Entity<MiPersona>(entity =>
        {
            entity.HasKey(e => e.PerId);

            entity.ToTable("MI_PERSONAS", "RUV_TRANSVERSALES", t => t.ExcludeFromMigrations());

            entity.Property(e => e.PerId)
                .ValueGeneratedNever()
                .HasColumnType("NUMBER")
                .HasColumnName("PER_ID");
            entity.Property(e => e.PerTipodoc)
                .HasColumnType("NUMBER")
                .HasColumnName("PER_TIPODOC");
            entity.Property(e => e.PerDocumento)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PER_DOCUMENTO");
            entity.Property(e => e.PerNombre1)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("PER_NOMBRE1");
            entity.Property(e => e.PerNombre2)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("PER_NOMBRE2");
            entity.Property(e => e.PerApellido1)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("PER_APELLIDO1");
            entity.Property(e => e.PerApellido2)
                .HasMaxLength(75)
                .IsUnicode(false)
                .HasColumnName("PER_APELLIDO2");
            entity.Property(e => e.PerFchNacimiento)
                .HasColumnType("DATE")
                .HasColumnName("PER_FCH_NACIMIENTO");
        });
    }
}
