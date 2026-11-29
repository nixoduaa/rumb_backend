using Entities.Models.MujeresBuscadoras;
using Microsoft.EntityFrameworkCore;

namespace Repository.MujeresBuscadoras;

/// <summary>
/// DbContext del esquema RUMB (Oracle, servicio ruvdes).
/// Generado desde el diagnóstico de estructura del 2026-11-24 (01:37), con los ajustes de
/// ajustes_transmision_rumb_2026-11-24.sql. Los borradores están en .Borradores.cs y
/// MI_PERSONAS (RUV_TRANSVERSALES) en .MiPersonas.cs.
/// </summary>
public partial class RepositoryMujeresBuscadorasContext : DbContext
{
    public RepositoryMujeresBuscadorasContext()
    {
    }

    public RepositoryMujeresBuscadorasContext(DbContextOptions<RepositoryMujeresBuscadorasContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AtencionProteccionResp> AtencionProteccionResps { get; set; }

    public virtual DbSet<AutenticacionSolicitud> AutenticacionSolicitudes { get; set; }

    public virtual DbSet<CaractDif> CaractDifs { get; set; }

    public virtual DbSet<CaractDiscapacidad> CaractDiscapacidades { get; set; }

    public virtual DbSet<DanosPercibidos> DanosPercibidos { get; set; }

    public virtual DbSet<DatosContacto> DatosContactos { get; set; }

    public virtual DbSet<DetalleDevolucion> DetalleDevoluciones { get; set; }

    public virtual DbSet<DevolucionSolicitud> DevolucionSolicitudes { get; set; }

    public virtual DbSet<DocumentoAportado> DocumentoAportados { get; set; }

    public virtual DbSet<EstadoActual> EstadoActuales { get; set; }

    public virtual DbSet<EstadoSolicitud> EstadoSolicitudes { get; set; }

    public virtual DbSet<InfComplementaria> InfComplementarias { get; set; }

    public virtual DbSet<LaboresBusqueda> LaboresBusquedas { get; set; }

    public virtual DbSet<LaboresBusquedaResp> LaboresBusquedaResps { get; set; }

    public virtual DbSet<LugarOcurrencia> LugarOcurrencias { get; set; }

    public virtual DbSet<ObservacionValoracion> ObservacionValoraciones { get; set; }

    public virtual DbSet<PersonaAfectada> PersonaAfectadas { get; set; }

    public virtual DbSet<Pregunta> Preguntas { get; set; }

    public virtual DbSet<RolPersonaSolicitud> RolPersonaSolicitudes { get; set; }

    public virtual DbSet<Solicitud> Solicitudes { get; set; }

    public virtual DbSet<ValoracionSolicitud> ValoracionSolicitudes { get; set; }

    public virtual DbSet<VerificaProced> VerificaProcedes { get; set; }

    public virtual DbSet<ViolenciaSobreviniente> ViolenciaSobrevinientes { get; set; }

    public virtual DbSet<ViolenciaSobrevinienteResp> ViolenciaSobrevinienteResps { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasDefaultSchema("RUMB")
            .UseCollation("USING_NLS_COMP");

        modelBuilder.Entity<AtencionProteccionResp>(entity =>
        {
            entity.HasKey(e => e.IdAtencionProteccion);

            entity.ToTable("ATENCION_PROTECCION_RESP", "RUMB");

            entity.HasIndex(e => e.IdHechoDeclarado, "ATENCION_PROT_RESP_HECHO_UK").IsUnique();

            entity.Property(e => e.IdAtencionProteccion)
                .ValueGeneratedOnAdd()
                .HasPrecision(18)
                .HasColumnName("ID_ATENCION_PROTECCION");
            entity.Property(e => e.IdHechoDeclarado)
                .HasPrecision(18)
                .HasColumnName("ID_HECHO_DECLARADO");
            entity.Property(e => e.IndSolicitoAtencion)
                .HasColumnName("IND_SOLICITO_ATENCION");
            entity.Property(e => e.NomEntidad)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("NOM_ENTIDAD");
            entity.Property(e => e.IndRecibioAtencion)
                .HasColumnName("IND_RECIBIO_ATENCION");
            entity.Property(e => e.DescTipoAtencion)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("DESC_TIPO_ATENCION");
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

        modelBuilder.Entity<AutenticacionSolicitud>(entity =>
        {
            entity.HasKey(e => e.IdAutenticacion);

            entity.ToTable("AUTENTICACION_SOLICITUD", "RUMB");

            entity.Property(e => e.IdAutenticacion)
                .ValueGeneratedOnAdd()
                .HasPrecision(18)
                .HasColumnName("ID_AUTENTICACION");
            entity.Property(e => e.IdPersonaSolicitud)
                .HasPrecision(18)
                .HasColumnName("ID_PERSONA_SOLICITUD");
            entity.Property(e => e.IdTipoAutenticacion)
                .HasPrecision(18)
                .HasColumnName("ID_TIPO_AUTENTICACION");
            entity.Property(e => e.IdDocumentoArchidu)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("ID_DOCUMENTO_ARCHIDU");
            entity.Property(e => e.UrlDocumento)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("URL_DOCUMENTO");
            entity.Property(e => e.NomDocumento)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("NOM_DOCUMENTO");
            entity.Property(e => e.TamanoDocumento)
                .HasPrecision(10)
                .HasColumnName("TAMANO_DOCUMENTO");
            entity.Property(e => e.IdTipoDocumento)
                .HasPrecision(18)
                .HasColumnName("ID_TIPO_DOCUMENTO");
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
            entity.Property(e => e.TipoContenido)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("TIPO_CONTENIDO");

            entity.HasOne(d => d.IdPersonaSolicitudNavigation).WithMany(p => p.AutenticacionSolicitudes)
                .HasForeignKey(d => d.IdPersonaSolicitud)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("AUTENTICACION_SOLICITUD_ROL_PERSONA_SOLICITUD_FK");
        });

        modelBuilder.Entity<CaractDif>(entity =>
        {
            entity.HasKey(e => e.IdCaractDif);

            entity.ToTable("CARACT_DIF", "RUMB");

            entity.HasIndex(e => e.IdPersonaAfectada, "CARACT_DIF_PERSONA_AFECTADA").IsUnique();

            entity.Property(e => e.IdCaractDif)
                .ValueGeneratedOnAdd()
                .HasPrecision(18)
                .HasColumnName("ID_CARACT_DIF");
            entity.Property(e => e.IdPersonaAfectada)
                .HasPrecision(18)
                .HasColumnName("ID_PERSONA_AFECTADA");
            entity.Property(e => e.NumConsecPersona)
                .HasPrecision(3)
                .HasColumnName("NUM_CONSEC_PERSONA");
            entity.Property(e => e.IdRelacionPersona)
                .HasPrecision(18)
                .HasColumnName("ID_RELACION_PERSONA");
            entity.Property(e => e.IdSexo)
                .HasPrecision(18)
                .HasColumnName("ID_SEXO");
            entity.Property(e => e.IdOrientacionSexual)
                .HasPrecision(18)
                .HasColumnName("ID_ORIENTACION_SEXUAL");
            entity.Property(e => e.IdIdentidadGenero)
                .HasPrecision(18)
                .HasColumnName("ID_IDENTIDAD_GENERO");
            entity.Property(e => e.IndCampesino)
                .HasColumnName("IND_CAMPESINO");
            entity.Property(e => e.IndCabezaFamilia)
                .HasColumnName("IND_CABEZA_FAMILIA");
            entity.Property(e => e.IndGestanteLactante)
                .HasColumnName("IND_GESTANTE_LACTANTE");
            entity.Property(e => e.IndPersonaCuidadora)
                .HasColumnName("IND_PERSONA_CUIDADORA");
            entity.Property(e => e.IdRegimenEsp)
                .HasPrecision(18)
                .HasColumnName("ID_REGIMEN_ESP");
            entity.Property(e => e.IndPersonaDesaparecida)
                .HasColumnName("IND_PERSONA_DESAPARECIDA");
            entity.Property(e => e.IdPertenenciaEtnica)
                .HasPrecision(18)
                .HasColumnName("ID_PERTENENCIA_ETNICA");
            entity.Property(e => e.NomConseOrganiComuni)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("NOM_CONSE_ORGANI_COMUNI");
            entity.Property(e => e.NomKumpaniaVitsa)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("NOM_KUMPANIA_VITSA");
            entity.Property(e => e.NomPuebloResguardo)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("NOM_PUEBLO_RESGUARDO");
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
            entity.Property(e => e.DescActividadOtra)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("DESC_ACTIVIDAD_OTRA");
            entity.Property(e => e.DescRolOtro)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("DESC_ROL_OTRO");
            entity.Property(e => e.NomIdentitario)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("NOM_IDENTITARIO");

            entity.HasOne(d => d.IdPersonaAfectadaNavigation).WithOne(p => p.CaractDif)
                .HasForeignKey<CaractDif>(d => d.IdPersonaAfectada)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("CARACT_DIF_PERSONA_AFECTADA_FK");
        });

        modelBuilder.Entity<CaractDiscapacidad>(entity =>
        {
            entity.HasKey(e => e.IdCaractDiscapacidad);

            entity.ToTable("CARACT_DISCAPACIDAD", "RUMB");

            entity.Property(e => e.IdCaractDiscapacidad)
                .ValueGeneratedOnAdd()
                .HasPrecision(18)
                .HasColumnName("ID_CARACT_DISCAPACIDAD");
            entity.Property(e => e.IdCaractDif)
                .HasPrecision(18)
                .HasColumnName("ID_CARACT_DIF");
            entity.Property(e => e.IdDiscapacidad)
                .HasPrecision(18)
                .HasColumnName("ID_DISCAPACIDAD");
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

            entity.HasOne(d => d.IdCaractDifNavigation).WithMany(p => p.CaractDiscapacidades)
                .HasForeignKey(d => d.IdCaractDif)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("CARACT_DISCAPACIDAD_CDIF_FK");
        });

        modelBuilder.Entity<DanosPercibidos>(entity =>
        {
            entity.HasKey(e => e.IdDanosPercibidos);

            entity.ToTable("DANOS_PERCIBIDOS", "RUMB");

            entity.HasIndex(e => new { e.IdPersonaAfectada, e.IdPregunta }, "DANOS_PERCIBIDOS_UN").IsUnique();

            entity.Property(e => e.IdDanosPercibidos)
                .ValueGeneratedOnAdd()
                .HasPrecision(18)
                .HasColumnName("ID_DANOS_PERCIBIDOS");
            entity.Property(e => e.IdPersonaAfectada)
                .HasPrecision(18)
                .HasColumnName("ID_PERSONA_AFECTADA");
            entity.Property(e => e.IdPregunta)
                .HasPrecision(18)
                .HasColumnName("ID_PREGUNTA");
            entity.Property(e => e.IndRespuesta)
                .HasColumnType("NUMBER(20)")
                .HasColumnName("IND_RESPUESTA");
            entity.Property(e => e.DescRespuesta)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("DESC_RESPUESTA");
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

            entity.HasOne(d => d.IdPersonaAfectadaNavigation).WithMany(p => p.DanosPercibidos)
                .HasForeignKey(d => d.IdPersonaAfectada)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("DANOS_PERCIBIDOS_PERSONA_AFECTADA_FK");
            entity.HasOne(d => d.IdPreguntaNavigation).WithMany(p => p.DanosPercibidos)
                .HasForeignKey(d => d.IdPregunta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("DANOS_PERCIBIDOS_PREGUNTA_FK");
        });

        modelBuilder.Entity<DatosContacto>(entity =>
        {
            entity.HasKey(e => e.IdContacto);

            entity.ToTable("DATOS_CONTACTO", "RUMB");

            entity.Property(e => e.IdContacto)
                .ValueGeneratedOnAdd()
                .HasPrecision(18)
                .HasColumnName("ID_CONTACTO");
            entity.Property(e => e.PerId)
                .HasPrecision(18)
                .HasColumnName("PER_ID");
            entity.Property(e => e.IdTipoContacto)
                .HasPrecision(18)
                .HasColumnName("ID_TIPO_CONTACTO");
            entity.Property(e => e.IdPaisContacto)
                .HasPrecision(18)
                .HasColumnName("ID_PAIS_CONTACTO");
            entity.Property(e => e.IdDptoContacto)
                .HasPrecision(18)
                .HasColumnName("ID_DPTO_CONTACTO");
            entity.Property(e => e.IdMpioContacto)
                .HasPrecision(18)
                .HasColumnName("ID_MPIO_CONTACTO");
            entity.Property(e => e.BarrioContacto)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("BARRIO_CONTACTO");
            entity.Property(e => e.DireccionContacto)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("DIRECCION_CONTACTO");
            entity.Property(e => e.IndicativoInternacional)
                .HasMaxLength(5)
                .IsUnicode(false)
                .HasColumnName("INDICATIVO_INTERNACIONAL");
            entity.Property(e => e.Fijo)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("FIJO");
            entity.Property(e => e.Celular)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("CELULAR");
            entity.Property(e => e.CorreoElectronico)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CORREO_ELECTRONICO");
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
            entity.Property(e => e.VeredaContacto)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("VEREDA_CONTACTO");
            entity.Property(e => e.LocalidadContacto)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("LOCALIDAD_CONTACTO");
        });

        modelBuilder.Entity<DetalleDevolucion>(entity =>
        {
            entity.HasKey(e => e.IdDetalleDevolucion);

            entity.ToTable("DETALLE_DEVOLUCION", "RUMB");

            entity.Property(e => e.IdDetalleDevolucion)
                .ValueGeneratedOnAdd()
                .HasPrecision(18)
                .HasColumnName("ID_DETALLE_DEVOLUCION");
            entity.Property(e => e.IdDevolucion)
                .HasPrecision(18)
                .HasColumnName("ID_DEVOLUCION");
            entity.Property(e => e.IdRazonDevolucion)
                .HasPrecision(18)
                .HasColumnName("ID_RAZON_DEVOLUCION");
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

            entity.HasOne(d => d.IdDevolucionNavigation).WithMany(p => p.DetalleDevoluciones)
                .HasForeignKey(d => d.IdDevolucion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("DETALLE_DEV_DEV_FK");
        });

        modelBuilder.Entity<DevolucionSolicitud>(entity =>
        {
            entity.HasKey(e => e.IdDevolucion);

            entity.ToTable("DEVOLUCION_SOLICITUD", "RUMB");

            entity.Property(e => e.IdDevolucion)
                .ValueGeneratedOnAdd()
                .HasPrecision(18)
                .HasColumnName("ID_DEVOLUCION");
            entity.Property(e => e.IdValoracion)
                .HasPrecision(18)
                .HasColumnName("ID_VALORACION");
            entity.Property(e => e.NumDevolucion)
                .HasPrecision(5)
                .HasColumnName("NUM_DEVOLUCION");
            entity.Property(e => e.FecDevolucion)
                .HasPrecision(6)
                .HasColumnName("FEC_DEVOLUCION");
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

            entity.HasOne(d => d.IdValoracionNavigation).WithMany(p => p.DevolucionSolicitudes)
                .HasForeignKey(d => d.IdValoracion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("DEVOLUCION_SOLICITUD_VAL_FK");
        });

        modelBuilder.Entity<DocumentoAportado>(entity =>
        {
            entity.HasKey(e => e.IdDocumentoAportado);

            entity.ToTable("DOCUMENTO_APORTADO", "RUMB");

            entity.Property(e => e.IdDocumentoAportado)
                .ValueGeneratedOnAdd()
                .HasPrecision(18)
                .HasColumnName("ID_DOCUMENTO_APORTADO");
            entity.Property(e => e.IdSolicitud)
                .HasPrecision(18)
                .HasColumnName("ID_SOLICITUD");
            entity.Property(e => e.IdDocumentoArchidu)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("ID_DOCUMENTO_ARCHIDU");
            entity.Property(e => e.UrlDocumento)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("URL_DOCUMENTO");
            entity.Property(e => e.NomDocumento)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("NOM_DOCUMENTO");
            entity.Property(e => e.TamanoDocumento)
                .HasPrecision(10)
                .HasColumnName("TAMANO_DOCUMENTO");
            entity.Property(e => e.IdTipoDocumento)
                .HasPrecision(18)
                .HasColumnName("ID_TIPO_DOCUMENTO");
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
            entity.Property(e => e.TipoContenido)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("TIPO_CONTENIDO");

            entity.HasOne(d => d.IdSolicitudNavigation).WithMany(p => p.DocumentoAportados)
                .HasForeignKey(d => d.IdSolicitud)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("DOCUMENTO_APORTADO_SOLICITUD_FK");
        });

        modelBuilder.Entity<EstadoActual>(entity =>
        {
            entity.HasKey(e => e.IdEstadoActual);

            entity.ToTable("ESTADO_ACTUAL", "RUMB");

            entity.HasIndex(e => new { e.IdPersonaAfectada, e.IdPregunta }, "ESTADO_ACTUAL_PREGUNTA_UK").IsUnique();

            entity.Property(e => e.IdEstadoActual)
                .ValueGeneratedOnAdd()
                .HasPrecision(18)
                .HasColumnName("ID_ESTADO_ACTUAL");
            entity.Property(e => e.IdPersonaAfectada)
                .HasPrecision(18)
                .HasColumnName("ID_PERSONA_AFECTADA");
            entity.Property(e => e.IdPregunta)
                .HasPrecision(18)
                .HasColumnName("ID_PREGUNTA");
            entity.Property(e => e.IndRespuesta)
                .HasColumnType("NUMBER(20)")
                .HasColumnName("IND_RESPUESTA");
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

            entity.HasOne(d => d.IdPersonaAfectadaNavigation).WithMany(p => p.EstadoActuales)
                .HasForeignKey(d => d.IdPersonaAfectada)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ESTADO_ACTUAL_PERSONA_AFECTADA_FK");
            entity.HasOne(d => d.IdPreguntaNavigation).WithMany(p => p.EstadoActuales)
                .HasForeignKey(d => d.IdPregunta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ESTADO_ACTUAL_PREGUNTA_FK");
        });

        modelBuilder.Entity<EstadoSolicitud>(entity =>
        {
            entity.HasKey(e => e.IdEstadoSolicitud);

            entity.ToTable("ESTADO_SOLICITUD", "RUMB");

            entity.Property(e => e.IdEstadoSolicitud)
                .ValueGeneratedOnAdd()
                .HasPrecision(18)
                .HasColumnName("ID_ESTADO_SOLICITUD");
            entity.Property(e => e.IdSolicitud)
                .HasPrecision(18)
                .HasColumnName("ID_SOLICITUD");
            entity.Property(e => e.IdEstado)
                .HasPrecision(18)
                .HasColumnName("ID_ESTADO");
            entity.Property(e => e.FecEstado)
                .HasColumnType("DATE")
                .HasColumnName("FEC_ESTADO");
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

            entity.HasOne(d => d.IdSolicitudNavigation).WithMany(p => p.EstadoSolicitudes)
                .HasForeignKey(d => d.IdSolicitud)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ESTADO_SOLICITUD_SOLICITUD_FK");
        });

        modelBuilder.Entity<InfComplementaria>(entity =>
        {
            entity.HasKey(e => e.IdInfComplement);

            entity.ToTable("INF_COMPLEMENTARIA", "RUMB");

            entity.HasIndex(e => e.IdSolicitud, "INF_COMPLEMENTARIA_IDX").IsUnique();

            entity.Property(e => e.IdInfComplement)
                .ValueGeneratedOnAdd()
                .HasPrecision(18)
                .HasColumnName("ID_INF_COMPLEMENT");
            entity.Property(e => e.IdSolicitud)
                .HasPrecision(18)
                .HasColumnName("ID_SOLICITUD");
            entity.Property(e => e.DescComplementaria)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .HasColumnName("DESC_COMPLEMENTARIA");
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

            entity.HasOne(d => d.IdSolicitudNavigation).WithOne(p => p.InfComplementaria)
                .HasForeignKey<InfComplementaria>(d => d.IdSolicitud)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("INF_COMPLEMENTARIA_SOLICITUD_FK");
        });

        modelBuilder.Entity<LaboresBusqueda>(entity =>
        {
            entity.HasKey(e => e.IdLaboresBusqueda);

            entity.ToTable("LABORES_BUSQUEDA", "RUMB");

            entity.HasIndex(e => e.IdPersonaAfectada, "LABORES_BUSQUEDA_PERSONA_UK").IsUnique();

            entity.Property(e => e.IdLaboresBusqueda)
                .ValueGeneratedOnAdd()
                .HasPrecision(18)
                .HasColumnName("ID_LABORES_BUSQUEDA");
            entity.Property(e => e.IdPersonaAfectada)
                .HasPrecision(18)
                .HasColumnName("ID_PERSONA_AFECTADA");
            entity.Property(e => e.FecInicioBusqueda)
                .HasColumnType("DATE")
                .HasColumnName("FEC_INICIO_BUSQUEDA");
            entity.Property(e => e.IdPaisInicio)
                .HasPrecision(18)
                .HasColumnName("ID_PAIS_INICIO");
            entity.Property(e => e.IdDptoInicio)
                .HasPrecision(18)
                .HasColumnName("ID_DPTO_INICIO");
            entity.Property(e => e.IdMpioInicio)
                .HasPrecision(18)
                .HasColumnName("ID_MPIO_INICIO");
            entity.Property(e => e.IndPerteneceOrganizacion)
                .HasColumnName("IND_PERTENECE_ORGANIZACION");
            entity.Property(e => e.NomOrganizacionPertenece)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("NOM_ORGANIZACION_PERTENECE");
            entity.Property(e => e.IndAcompanadaBusqueda)
                .HasColumnName("IND_ACOMPANADA_BUSQUEDA");
            entity.Property(e => e.NomOrganizacionAcompana)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("NOM_ORGANIZACION_ACOMPANA");
            entity.Property(e => e.IndContinuaBusqueda)
                .HasColumnName("IND_CONTINUA_BUSQUEDA");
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

            entity.HasOne(d => d.IdPersonaAfectadaNavigation).WithOne(p => p.LaboresBusqueda)
                .HasForeignKey<LaboresBusqueda>(d => d.IdPersonaAfectada)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("LABORES_BUSQUEDA_PERSONA_AFECTADA_FK");
        });

        modelBuilder.Entity<LaboresBusquedaResp>(entity =>
        {
            entity.HasKey(e => e.IdLaboresBusquedaResp);

            entity.ToTable("LABORES_BUSQUEDA_RESP", "RUMB");

            entity.HasIndex(e => new { e.IdLaboresBusqueda, e.IdPregunta }, "LABORES_BUSQUEDA_RESP_PREGUNTA_UK").IsUnique();

            entity.Property(e => e.IdLaboresBusquedaResp)
                .ValueGeneratedOnAdd()
                .HasPrecision(18)
                .HasColumnName("ID_LABORES_BUSQUEDA_RESP");
            entity.Property(e => e.IdLaboresBusqueda)
                .HasPrecision(18)
                .HasColumnName("ID_LABORES_BUSQUEDA");
            entity.Property(e => e.IdPregunta)
                .HasPrecision(18)
                .HasColumnName("ID_PREGUNTA");
            entity.Property(e => e.IndRespuesta)
                .HasColumnType("NUMBER(20)")
                .HasColumnName("IND_RESPUESTA");
            entity.Property(e => e.DescRespuesta)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("DESC_RESPUESTA");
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

            entity.HasOne(d => d.IdLaboresBusquedaNavigation).WithMany(p => p.LaboresBusquedaResps)
                .HasForeignKey(d => d.IdLaboresBusqueda)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("LABORES_BUSQUEDA_PREG_LABORES_BUSQUEDA_FK");
            entity.HasOne(d => d.IdPreguntaNavigation).WithMany(p => p.LaboresBusquedaResps)
                .HasForeignKey(d => d.IdPregunta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("LABORES_BUSQUEDA_RESP_PREGUNTA_FK");
        });

        modelBuilder.Entity<LugarOcurrencia>(entity =>
        {
            entity.HasKey(e => e.IdLugarOcurre);

            entity.ToTable("LUGAR_OCURRENCIA", "RUMB");

            entity.HasIndex(e => e.IdPersonaAfectada, "LUGAR_OCURRENCIA_PERSONA_UK").IsUnique();

            entity.Property(e => e.IdLugarOcurre)
                .ValueGeneratedOnAdd()
                .HasPrecision(18)
                .HasColumnName("ID_LUGAR_OCURRE");
            entity.Property(e => e.IdPersonaAfectada)
                .HasPrecision(18)
                .HasColumnName("ID_PERSONA_AFECTADA");
            entity.Property(e => e.IdTipoTerritorio)
                .HasPrecision(18)
                .HasColumnName("ID_TIPO_TERRITORIO");
            entity.Property(e => e.IdPaisDesaparece)
                .HasPrecision(18)
                .HasColumnName("ID_PAIS_DESAPARECE");
            entity.Property(e => e.IdDptoDesaparece)
                .HasPrecision(18)
                .HasColumnName("ID_DPTO_DESAPARECE");
            entity.Property(e => e.IdMpioCiudadDesaparece)
                .HasPrecision(18)
                .HasColumnName("ID_MPIO_CIUDAD_DESAPARECE");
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

            entity.HasOne(d => d.IdPersonaAfectadaNavigation).WithOne(p => p.LugarOcurrencia)
                .HasForeignKey<LugarOcurrencia>(d => d.IdPersonaAfectada)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("LUGAR_OCURRE_PER_AFEC_FK");
        });

        modelBuilder.Entity<ObservacionValoracion>(entity =>
        {
            entity.HasKey(e => e.IdObservacion);

            entity.ToTable("OBSERVACION_VALORACION", "RUMB");

            entity.Property(e => e.IdObservacion)
                .ValueGeneratedOnAdd()
                .HasPrecision(18)
                .HasColumnName("ID_OBSERVACION");
            entity.Property(e => e.IdValoracion)
                .HasPrecision(18)
                .HasColumnName("ID_VALORACION");
            entity.Property(e => e.IdTipoObs)
                .HasPrecision(18)
                .HasColumnName("ID_TIPO_OBS");
            entity.Property(e => e.ObsValoracion)
                .HasMaxLength(4000)
                .IsUnicode(false)
                .HasColumnName("OBS_VALORACION");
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

            entity.HasOne(d => d.IdValoracionNavigation).WithMany(p => p.ObservacionValoraciones)
                .HasForeignKey(d => d.IdValoracion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("OBS_VALORACION_FK");
        });

        modelBuilder.Entity<PersonaAfectada>(entity =>
        {
            entity.HasKey(e => e.IdPersonaAfectada);

            entity.ToTable("PERSONA_AFECTADA", "RUMB");

            entity.HasIndex(e => new { e.PerId, e.IdSolicitud }, "PERSONA_AFECTADA_UN").IsUnique();

            entity.Property(e => e.IdPersonaAfectada)
                .ValueGeneratedOnAdd()
                .HasPrecision(18)
                .HasColumnName("ID_PERSONA_AFECTADA");
            entity.Property(e => e.PerId)
                .HasPrecision(18)
                .HasColumnName("PER_ID");
            entity.Property(e => e.IdSolicitud)
                .HasPrecision(18)
                .HasColumnName("ID_SOLICITUD");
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
            entity.Property(e => e.IdPaisNacionalidad)
                .HasPrecision(18)
                .HasColumnName("ID_PAIS_NACIONALIDAD");

            entity.HasOne(d => d.IdSolicitudNavigation).WithMany(p => p.PersonaAfectadas)
                .HasForeignKey(d => d.IdSolicitud)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("PER_AFEC_SOLICITUD_FK");
        });

        modelBuilder.Entity<Pregunta>(entity =>
        {
            entity.HasKey(e => e.IdPregunta);

            entity.ToTable("PREGUNTA", "RUMB");

            entity.Property(e => e.IdPregunta)
                .ValueGeneratedOnAdd()
                .HasPrecision(18)
                .HasColumnName("ID_PREGUNTA");
            entity.Property(e => e.Seccion)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("SECCION");
            entity.Property(e => e.Bloque)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("BLOQUE");
            entity.Property(e => e.Prefijo)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("PREFIJO");
            entity.Property(e => e.TextoPregunta)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("PREGUNTA");
            entity.Property(e => e.DescPregunta)
                .HasMaxLength(1000)
                .IsUnicode(false)
                .HasColumnName("DESC_PREGUNTA");
            entity.Property(e => e.IdPadre)
                .HasPrecision(18)
                .HasColumnName("ID_PADRE");
            entity.Property(e => e.Orden)
                .HasPrecision(4)
                .HasColumnName("ORDEN");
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

        modelBuilder.Entity<RolPersonaSolicitud>(entity =>
        {
            entity.HasKey(e => e.IdPersonaSolicitud);

            entity.ToTable("ROL_PERSONA_SOLICITUD", "RUMB");

            entity.Property(e => e.IdPersonaSolicitud)
                .ValueGeneratedOnAdd()
                .HasPrecision(18)
                .HasColumnName("ID_PERSONA_SOLICITUD");
            entity.Property(e => e.IdSolicitud)
                .HasPrecision(18)
                .HasColumnName("ID_SOLICITUD");
            entity.Property(e => e.PerId)
                .HasPrecision(18)
                .HasColumnName("PER_ID");
            entity.Property(e => e.IdRolPersona)
                .HasPrecision(18)
                .HasColumnName("ID_ROL_PERSONA");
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

            entity.HasOne(d => d.IdSolicitudNavigation).WithMany(p => p.RolPersonaSolicitudes)
                .HasForeignKey(d => d.IdSolicitud)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("ROL_PERSONA_SOLICITUD_SOLICITUD_FK");
        });

        modelBuilder.Entity<Solicitud>(entity =>
        {
            entity.HasKey(e => e.IdSolicitud);

            entity.ToTable("SOLICITUD", "RUMB");

            entity.HasIndex(e => e.NumFud, "SOLICITUD_NUM_FUD_UN").IsUnique();

            entity.Property(e => e.IdSolicitud)
                .ValueGeneratedOnAdd()
                .HasPrecision(18)
                .HasColumnName("ID_SOLICITUD");
            entity.Property(e => e.IdTipoSolicitud)
                .HasPrecision(18)
                .HasColumnName("ID_TIPO_SOLICITUD");
            entity.Property(e => e.NumFud)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("NUM_FUD");
            entity.Property(e => e.CodigoValidacion)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("CODIGO_VALIDACION");
            entity.Property(e => e.IdPaisDeclara)
                .HasPrecision(18)
                .HasColumnName("ID_PAIS_DECLARA");
            entity.Property(e => e.IdDptoDeclara)
                .HasPrecision(18)
                .HasColumnName("ID_DPTO_DECLARA");
            entity.Property(e => e.IdMpioDeclara)
                .HasPrecision(18)
                .HasColumnName("ID_MPIO_DECLARA");
            entity.Property(e => e.IdCiudad)
                .HasPrecision(18)
                .HasColumnName("ID_CIUDAD");
            entity.Property(e => e.IdEntidadAtiende)
                .HasPrecision(18)
                .HasColumnName("ID_ENTIDAD_ATIENDE");
            entity.Property(e => e.FecDeclara)
                .HasColumnType("DATE")
                .HasColumnName("FEC_DECLARA");
            entity.Property(e => e.IdConsulado)
                .HasPrecision(18)
                .HasColumnName("ID_CONSULADO");
            entity.Property(e => e.IndInterprete)
                .HasColumnName("IND_INTERPRETE");
            entity.Property(e => e.IdTipoInterprete)
                .HasPrecision(18)
                .HasColumnName("ID_TIPO_INTERPRETE");
            entity.Property(e => e.OtroInterprete)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("OTRO_INTERPRETE");
            entity.Property(e => e.IdTipoApoyo)
                .HasPrecision(18)
                .HasColumnName("ID_TIPO_APOYO");
            entity.Property(e => e.InstAutoridadCompetente)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("INST_AUTORIDAD_COMPETENTE");
            entity.Property(e => e.IndAutSms)
                .HasColumnName("IND_AUT_SMS");
            entity.Property(e => e.IndAutoCorreo)
                .HasColumnName("IND_AUTO_CORREO");
            entity.Property(e => e.IndMsvTelefonoFijo)
                .HasColumnName("IND_MSV_TELEFONO_FIJO");
            entity.Property(e => e.IndNotOtroMedio)
                .HasColumnName("IND_NOT_OTRO_MEDIO");
            entity.Property(e => e.DescOtroMedio)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("DESC_OTRO_MEDIO");
            entity.Property(e => e.IndAutNotifElec)
                .HasColumnName("IND_AUT_NOTIF_ELEC");
            entity.Property(e => e.IndAutUsoDatos)
                .HasColumnName("IND_AUT_USO_DATOS");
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

        modelBuilder.Entity<ValoracionSolicitud>(entity =>
        {
            entity.HasKey(e => e.IdValoracion);

            entity.ToTable("VALORACION_SOLICITUD", "RUMB");

            entity.HasIndex(e => e.IdSolicitud, "VALORACION_SOLICITUD_UK").IsUnique();

            entity.Property(e => e.IdValoracion)
                .ValueGeneratedOnAdd()
                .HasPrecision(18)
                .HasColumnName("ID_VALORACION");
            entity.Property(e => e.IdSolicitud)
                .HasPrecision(18)
                .HasColumnName("ID_SOLICITUD");
            entity.Property(e => e.IdGestorSolicitud)
                .HasPrecision(18)
                .HasColumnName("ID_GESTOR_SOLICITUD");
            entity.Property(e => e.FecInicio)
                .HasColumnType("DATE")
                .HasColumnName("FEC_INICIO");
            entity.Property(e => e.FecVence)
                .HasColumnType("DATE")
                .HasColumnName("FEC_VENCE");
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

            entity.HasOne(d => d.IdSolicitudNavigation).WithOne(p => p.ValoracionSolicitud)
                .HasForeignKey<ValoracionSolicitud>(d => d.IdSolicitud)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("VALORACION_SOLICITUD_FK");
        });

        modelBuilder.Entity<VerificaProced>(entity =>
        {
            entity.HasKey(e => e.IdVerifica);

            entity.ToTable("VERIFICA_PROCED", "RUMB");

            entity.HasIndex(e => e.IdSolicitud, "VERIFICA_PROCED_ID_SOLICITUD_UN").IsUnique();

            entity.Property(e => e.IdVerifica)
                .ValueGeneratedOnAdd()
                .HasPrecision(18)
                .HasColumnName("ID_VERIFICA");
            entity.Property(e => e.IdSolicitud)
                .HasPrecision(18)
                .HasColumnName("ID_SOLICITUD");
            entity.Property(e => e.IndEnmendarCorreg)
                .HasColumnName("IND_ENMENDAR_CORREG");
            entity.Property(e => e.DescEnmendarCorrige)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .HasColumnName("DESC_ENMENDAR_CORRIGE");
            entity.Property(e => e.IndAgregaComplement)
                .HasColumnName("IND_AGREGA_COMPLEMENT");
            entity.Property(e => e.DescAgregaComplement)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .HasColumnName("DESC_AGREGA_COMPLEMENT");
            entity.Property(e => e.CntDocsAportados)
                .HasPrecision(4)
                .HasColumnName("CNT_DOCS_APORTADOS");
            entity.Property(e => e.CntSoportes)
                .HasPrecision(4)
                .HasColumnName("CNT_SOPORTES");
            entity.Property(e => e.DescSoportes)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("DESC_SOPORTES");
            entity.Property(e => e.CntTotalFolios)
                .HasPrecision(4)
                .HasColumnName("CNT_TOTAL_FOLIOS");
            entity.Property(e => e.CargoFuncionario)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("CARGO_FUNCIONARIO");
            entity.Property(e => e.IndLeyoSolicitud)
                .HasColumnName("IND_LEYO_SOLICITUD");
            entity.Property(e => e.IndIncluyoCorrec)
                .HasColumnName("IND_INCLUYO_CORREC");
            entity.Property(e => e.IndOrientaTramite)
                .HasColumnName("IND_ORIENTA_TRAMITE");
            entity.Property(e => e.IndDeclSabeFirmar)
                .HasColumnName("IND_DECL_SABE_FIRMAR");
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

            entity.HasOne(d => d.IdSolicitudNavigation).WithOne(p => p.VerificaProced)
                .HasForeignKey<VerificaProced>(d => d.IdSolicitud)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("VERIFICA_PROCED_SOLICITUD_FK");
        });

        modelBuilder.Entity<ViolenciaSobreviniente>(entity =>
        {
            entity.HasKey(e => e.IdViolenciaSobreviniente);

            entity.ToTable("VIOLENCIA_SOBREVINIENTE", "RUMB");

            entity.HasIndex(e => e.IdPersonaAfectada, "VIOLENCIA_SOB_PERSONA_UK").IsUnique();

            entity.Property(e => e.IdViolenciaSobreviniente)
                .ValueGeneratedOnAdd()
                .HasPrecision(18)
                .HasColumnName("ID_VIOLENCIA_SOBREVINIENTE");
            entity.Property(e => e.IdPersonaAfectada)
                .HasPrecision(18)
                .HasColumnName("ID_PERSONA_AFECTADA");
            entity.Property(e => e.NomEntidadAcudio)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("NOM_ENTIDAD_ACUDIO");
            entity.Property(e => e.NomPersonaAgresora)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("NOM_PERSONA_AGRESORA");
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

            entity.HasOne(d => d.IdPersonaAfectadaNavigation).WithOne(p => p.ViolenciaSobreviniente)
                .HasForeignKey<ViolenciaSobreviniente>(d => d.IdPersonaAfectada)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("VIOLENCIA_SOB_PERSONA_AFECTADA_FK");
        });

        modelBuilder.Entity<ViolenciaSobrevinienteResp>(entity =>
        {
            entity.HasKey(e => e.IdViolenciaSobrevinienteResp);

            entity.ToTable("VIOLENCIA_SOBREVINIENTE_RESP", "RUMB");

            entity.HasIndex(e => new { e.IdViolenciaSobreviniente, e.IdPregunta }, "VIOLENCIA_SOB_RESP_PREGUNTA_UK").IsUnique();

            entity.Property(e => e.IdViolenciaSobrevinienteResp)
                .ValueGeneratedOnAdd()
                .HasPrecision(18)
                .HasColumnName("ID_VIOLENCIA_SOBREVINIENTE_RESP");
            entity.Property(e => e.IdViolenciaSobreviniente)
                .HasPrecision(18)
                .HasColumnName("ID_VIOLENCIA_SOBREVINIENTE");
            entity.Property(e => e.IdPregunta)
                .HasPrecision(18)
                .HasColumnName("ID_PREGUNTA");
            entity.Property(e => e.IndRespuesta)
                .HasColumnType("NUMBER(20)")
                .HasColumnName("IND_RESPUESTA");
            entity.Property(e => e.DescRespuesta)
                .HasMaxLength(500)
                .IsUnicode(false)
                .HasColumnName("DESC_RESPUESTA");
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

            entity.HasOne(d => d.IdPreguntaNavigation).WithMany(p => p.ViolenciaSobrevinienteResps)
                .HasForeignKey(d => d.IdPregunta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("VIOLENCIA_SOBREVINIENTE_RESP_PREGUNTA_FK");
            entity.HasOne(d => d.IdViolenciaSobrevinienteNavigation).WithMany(p => p.ViolenciaSobrevinienteResps)
                .HasForeignKey(d => d.IdViolenciaSobreviniente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("VIOLENCIA_SOBREVINIENTE_RESP_VIOLENCIA_SOBREVINIENTE_FK");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
