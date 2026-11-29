using Entities.Models.MujeresBuscadoras;
using Microsoft.EntityFrameworkCore;

namespace Repository.MujeresBuscadoras;

/// <summary>
/// Actividades y roles en la comunidad de una persona (Sección 2 E, selección múltiple), hijas de CARACT_DIF
/// como CARACT_DISCAPACIDAD. Se mantienen en un archivo aparte para que no se pierdan si se vuelve a generar
/// el contexto de RUMB.
/// </summary>
public partial class RepositoryMujeresBuscadorasContext
{
    public virtual DbSet<CaractActividadLabor> CaractActividadesLabor { get; set; }

    public virtual DbSet<CaractRolComunidad> CaractRolesComunidad { get; set; }

    private static void ConfigurarCaracterizacion(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CaractActividadLabor>(entity =>
        {
            entity.HasKey(e => e.IdCaractActividadLabor);

            entity.ToTable("CARACT_ACTIVIDAD_LABOR", "RUMB");

            entity.HasIndex(e => e.IdCaractDif, "CARACT_ACTIVIDAD_LABOR_CDIF_IDX");

            entity.Property(e => e.IdCaractActividadLabor)
                .ValueGeneratedOnAdd()
                .HasPrecision(18)
                .HasColumnName("ID_CARACT_ACTIVIDAD_LABOR");
            entity.Property(e => e.IdCaractDif)
                .HasPrecision(18)
                .HasColumnName("ID_CARACT_DIF");
            entity.Property(e => e.IdActividadLabor)
                .HasPrecision(18)
                .HasColumnName("ID_ACTIVIDAD_LABOR");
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

            entity.HasOne(d => d.IdCaractDifNavigation).WithMany(p => p.CaractActividadesLabor)
                .HasForeignKey(d => d.IdCaractDif)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("CARACT_ACTIVIDAD_LABOR_CDIF_FK");
        });

        modelBuilder.Entity<CaractRolComunidad>(entity =>
        {
            entity.HasKey(e => e.IdCaractRolComunidad);

            entity.ToTable("CARACT_ROL_COMUNIDAD", "RUMB");

            entity.HasIndex(e => e.IdCaractDif, "CARACT_ROL_COMUNIDAD_CDIF_IDX");

            entity.Property(e => e.IdCaractRolComunidad)
                .ValueGeneratedOnAdd()
                .HasPrecision(18)
                .HasColumnName("ID_CARACT_ROL_COMUNIDAD");
            entity.Property(e => e.IdCaractDif)
                .HasPrecision(18)
                .HasColumnName("ID_CARACT_DIF");
            entity.Property(e => e.IdRolComunidad)
                .HasPrecision(18)
                .HasColumnName("ID_ROL_COMUNIDAD");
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

            entity.HasOne(d => d.IdCaractDifNavigation).WithMany(p => p.CaractRolesComunidad)
                .HasForeignKey(d => d.IdCaractDif)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("CARACT_ROL_COMUNIDAD_CDIF_FK");
        });
    }
}
