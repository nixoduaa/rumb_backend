using Entities.Models.MujeresBuscadoras;
using Microsoft.EntityFrameworkCore;

namespace Repository.MujeresBuscadoras;

/// <summary>
/// Funcionarios que toman las solicitudes. Se mantiene en un archivo aparte para que no se pierda
/// si se vuelve a generar el contexto de RUMB.
/// </summary>
public partial class RepositoryMujeresBuscadorasContext
{
    public virtual DbSet<Funcionario> Funcionarios { get; set; }

    private static void ConfigurarFuncionarios(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Funcionario>(entity =>
        {
            entity.HasKey(e => e.IdFuncionario).HasName("FUNCIONARIO_PK");

            entity.ToTable("FUNCIONARIO", "RUMB");

            entity.HasIndex(e => new { e.IdTipoDoc, e.NumDoc }, "FUNCIONARIO_DOC_UK").IsUnique();

            entity.Property(e => e.IdFuncionario)
                .ValueGeneratedOnAdd()
                .HasPrecision(18)
                .HasColumnName("ID_FUNCIONARIO");
            entity.Property(e => e.IdVivanto)
                .HasPrecision(18)
                .HasColumnName("ID_VIVANTO");
            entity.Property(e => e.IdTipoDoc)
                .HasPrecision(18)
                .HasColumnName("ID_TIPO_DOC");
            entity.Property(e => e.NumDoc)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NUM_DOC");
            entity.Property(e => e.NombresApellidos)
                .HasMaxLength(300)
                .IsUnicode(false)
                .HasColumnName("NOMBRES_APELLIDOS");
            entity.Property(e => e.IndActivo)
                .HasColumnName("IND_ACTIVO");
            entity.Property(e => e.FecCrea)
                .HasPrecision(6)
                .HasColumnName("FEC_CREA");
            entity.Property(e => e.UsrCrea)
                .HasPrecision(18)
                .HasColumnName("USR_CREA");
            entity.Property(e => e.FecModifica)
                .HasPrecision(6)
                .HasColumnName("FEC_MODIFICA");
            entity.Property(e => e.UsrModifica)
                .HasPrecision(18)
                .HasColumnName("USR_MODIFICA");
        });
    }
}
