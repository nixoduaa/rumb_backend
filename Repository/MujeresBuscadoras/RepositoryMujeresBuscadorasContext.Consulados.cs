using Entities.Models.MujeresBuscadoras;
using Microsoft.EntityFrameworkCore;

namespace Repository.MujeresBuscadoras;

/// <summary>
/// Catálogo de consulados del Lugar de la Solicitud. Se mantiene en un archivo aparte para que no se pierda
/// si se vuelve a generar el contexto de RUMB.
/// </summary>
public partial class RepositoryMujeresBuscadorasContext
{
    public virtual DbSet<Consulado> Consulados { get; set; }

    private static void ConfigurarConsulados(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Consulado>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.ToTable("CONSULADO", "RUMB");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasPrecision(18)
                .HasColumnName("ID_CONSULADO");
            entity.Property(e => e.Nombre)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("NOMBRE");
            entity.Property(e => e.Abrev)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("ABREV");
            entity.Property(e => e.IdTipoEntidad)
                .HasPrecision(18)
                .HasColumnName("ID_TIPO_ENTIDAD");
            entity.Property(e => e.IdCiudad)
                .HasPrecision(18)
                .HasColumnName("ID_CIUDAD");
            entity.Property(e => e.IdSectorEstatal)
                .HasPrecision(18)
                .HasColumnName("ID_SECTOR_ESTATAL");
            entity.Property(e => e.IndActivo)
                .HasColumnName("IND_ACTIVO");
        });
    }
}
