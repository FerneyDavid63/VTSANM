using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Veterinaria.Models;

public partial class VeterinariaContext : DbContext
{
    public VeterinariaContext()
    {
    }

    public VeterinariaContext(DbContextOptions<VeterinariaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Citum> Cita { get; set; }

    public virtual DbSet<DetalleHistoriaClinica> DetalleHistoriaClinicas { get; set; }

    public virtual DbSet<EstadoCitum> EstadoCita { get; set; }

    public virtual DbSet<HistoriaClinica> HistoriaClinicas { get; set; }

    public virtual DbSet<Mascotum> Mascota { get; set; }

    public virtual DbSet<Persona> Personas { get; set; }

    public virtual DbSet<Rol> Rols { get; set; }

    public virtual DbSet<Servicio> Servicios { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<Vacuna> Vacunas { get; set; }

    public virtual DbSet<VacunaMascotum> VacunaMascota { get; set; }

    public virtual DbSet<Veterinario> Veterinarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer(
    "Server=DESKTOP-NM3RA4T;Database=VeterinariaDB;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Citum>(entity =>
        {
            entity.HasKey(e => e.IdCita).HasName("PK__Cita__394B020280AFEF37");

            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaHora)
                .HasColumnType("datetime")
                .HasColumnName("Fecha_Hora");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(300)
                .IsUnicode(false);

            entity.HasOne(d => d.EstadoNavigation).WithMany(p => p.Cita)
                .HasForeignKey(d => d.Estado)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Cita__Estado__6754599E");

            entity.HasOne(d => d.MascotaNavigation).WithMany(p => p.Cita)
                .HasForeignKey(d => d.Mascota)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Cita__Mascota__6477ECF3");

            entity.HasOne(d => d.ServicioNavigation).WithMany(p => p.Cita)
                .HasForeignKey(d => d.Servicio)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Cita__Servicio__66603565");

            entity.HasOne(d => d.VeterinarioNavigation).WithMany(p => p.Cita)
                .HasForeignKey(d => d.Veterinario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Cita__Veterinari__656C112C");
        });

        modelBuilder.Entity<DetalleHistoriaClinica>(entity =>
        {
            entity.HasKey(e => e.IdDetalle).HasName("PK__Detalle___E43646A50D03A71F");

            entity.ToTable("Detalle_Historia_Clinica");

            entity.Property(e => e.Diagnostico)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Fecha)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(1000)
                .IsUnicode(false);
            entity.Property(e => e.Tratamiento)
                .HasMaxLength(1000)
                .IsUnicode(false);

            entity.HasOne(d => d.CitaNavigation).WithMany(p => p.DetalleHistoriaClinicas)
                .HasForeignKey(d => d.Cita)
                .HasConstraintName("FK__Detalle_Hi__Cita__70DDC3D8");

            entity.HasOne(d => d.HistoriaClinicaNavigation).WithMany(p => p.DetalleHistoriaClinicas)
                .HasForeignKey(d => d.HistoriaClinica)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Detalle_H__Histo__6EF57B66");

            entity.HasOne(d => d.VeterinarioNavigation).WithMany(p => p.DetalleHistoriaClinicas)
                .HasForeignKey(d => d.Veterinario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Detalle_H__Veter__6FE99F9F");
        });

        modelBuilder.Entity<EstadoCitum>(entity =>
        {
            entity.HasKey(e => e.IdEstado).HasName("PK__Estado_C__FBB0EDC182999144");

            entity.ToTable("Estado_Cita");

            entity.HasIndex(e => e.NombreEstado, "UQ__Estado_C__6CE5061566E05880").IsUnique();

            entity.Property(e => e.NombreEstado)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<HistoriaClinica>(entity =>
        {
            entity.HasKey(e => e.IdHistoriaClinica).HasName("PK__Historia__36B024BC92081F02");

            entity.ToTable("Historia_Clinica");

            entity.HasIndex(e => e.Mascota, "UQ__Historia__5E830B9BE12A8B3E").IsUnique();

            entity.HasOne(d => d.MascotaNavigation).WithOne(p => p.HistoriaClinica)
                .HasForeignKey<HistoriaClinica>(d => d.Mascota)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Historia___Masco__6B24EA82");
        });

        modelBuilder.Entity<Mascotum>(entity =>
        {
            entity.HasKey(e => e.IdMascota).HasName("PK__Mascota__5C9C26F02DAB5368");

            entity.Property(e => e.Especie)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.NombreMascota)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Raza)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Sexo)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.DuenoNavigation).WithMany(p => p.Mascota)
                .HasForeignKey(d => d.Dueno)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Mascota__Dueno__60A75C0F");
        });

        modelBuilder.Entity<Persona>(entity =>
        {
            entity.HasKey(e => e.DocPersona).HasName("PK__Persona__139D1D1FA7AE39A8");

            entity.ToTable("Persona");

            entity.HasIndex(e => e.Email, "UQ__Persona__A9D105343F982255").IsUnique();

            entity.Property(e => e.DocPersona).ValueGeneratedNever();
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PrimerApellido)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PrimerNombre)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SegundoApellido)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.SegundoNombre)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Telefono)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.TipoDoc)
                .HasMaxLength(20)
                .IsUnicode(false);

            entity.HasMany(d => d.RolIdRols).WithMany(p => p.PersonaDocPersonas)
                .UsingEntity<Dictionary<string, object>>(
                    "PersonaRol",
                    r => r.HasOne<Rol>().WithMany()
                        .HasForeignKey("RolIdRol")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__Persona_R__Rol_I__5535A963"),
                    l => l.HasOne<Persona>().WithMany()
                        .HasForeignKey("PersonaDocPersona")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__Persona_R__Perso__5441852A"),
                    j =>
                    {
                        j.HasKey("PersonaDocPersona", "RolIdRol").HasName("PK__Persona___7077B6278914862D");
                        j.ToTable("Persona_Rol");
                        j.IndexerProperty<int>("PersonaDocPersona").HasColumnName("Persona_DocPersona");
                        j.IndexerProperty<int>("RolIdRol").HasColumnName("Rol_IdRol");
                    });
        });

        modelBuilder.Entity<Rol>(entity =>
        {
            entity.HasKey(e => e.IdRol).HasName("PK__Rol__2A49584C970FF66B");

            entity.ToTable("Rol");

            entity.HasIndex(e => e.NombreRol, "UQ__Rol__4F0B537F5BD8145D").IsUnique();

            entity.Property(e => e.NombreRol)
                .HasMaxLength(30)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Servicio>(entity =>
        {
            entity.HasKey(e => e.IdServicio).HasName("PK__Servicio__2DCCF9A254E8615A");

            entity.ToTable("Servicio");

            entity.Property(e => e.NombreServicio)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Precio).HasColumnType("decimal(10, 2)");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__Usuario__5B65BF97A719A318");

            entity.ToTable("Usuario");

            entity.HasIndex(e => e.PersonaDocPersona, "UQ__Usuario__C02EC912961AAAFB").IsUnique();

            entity.HasIndex(e => e.UserName, "UQ__Usuario__C9F284560A76C0C1").IsUnique();

            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.PersonaDocPersona).HasColumnName("Persona_DocPersona");
            entity.Property(e => e.UserName)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.HasOne(d => d.PersonaDocPersonaNavigation).WithOne(p => p.Usuario)
                .HasForeignKey<Usuario>(d => d.PersonaDocPersona)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Usuario__Persona__5165187F");
        });

        modelBuilder.Entity<Vacuna>(entity =>
        {
            entity.HasKey(e => e.IdVacuna).HasName("PK__Vacuna__405D49D92CEE368B");

            entity.ToTable("Vacuna");

            entity.Property(e => e.NombreVacuna)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<VacunaMascotum>(entity =>
        {
            entity.HasKey(e => e.IdVacunaMascota).HasName("PK__Vacuna_M__FCF343EBDF2BB9A6");

            entity.ToTable("Vacuna_Mascota");

            entity.HasOne(d => d.MascotaNavigation).WithMany(p => p.VacunaMascota)
                .HasForeignKey(d => d.Mascota)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Vacuna_Ma__Masco__75A278F5");

            entity.HasOne(d => d.VacunaNavigation).WithMany(p => p.VacunaMascota)
                .HasForeignKey(d => d.Vacuna)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Vacuna_Ma__Vacun__76969D2E");
        });

        modelBuilder.Entity<Veterinario>(entity =>
        {
            entity.HasKey(e => e.IdVeterinario).HasName("PK__Veterina__46A48A8ED269F140");

            entity.ToTable("Veterinario");

            entity.HasIndex(e => e.PersonaDocPersona, "UQ__Veterina__C02EC912A6055371").IsUnique();

            entity.Property(e => e.Especialidad)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PersonaDocPersona).HasColumnName("Persona_DocPersona");

            entity.HasOne(d => d.PersonaDocPersonaNavigation).WithOne(p => p.Veterinario)
                .HasForeignKey<Veterinario>(d => d.PersonaDocPersona)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Veterinar__Perso__59063A47");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
