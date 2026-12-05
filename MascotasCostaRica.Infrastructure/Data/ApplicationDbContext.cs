using Microsoft.EntityFrameworkCore;
using MascotasCostaRica.Domain;

namespace MascotasCostaRica.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Duenno> Duennos { get; set; }

    public virtual DbSet<Mascota> Mascotas { get; set; }

    public virtual DbSet<Cita> Citas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Duenno>(entity =>
        {
            entity.ToTable("Duenno");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Nombre).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Telefono).HasMaxLength(8).IsRequired();
        });

        modelBuilder.Entity<Mascota>(entity =>
        {
            entity.ToTable("Mascota", t => t.HasCheckConstraint("CK_Mascota_Edad", "[Edad] >= 0")); // La edad nunca es negativa, tambien se protege en la BD
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Nombre).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Especie).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Edad).IsRequired();

            // Un duenno no se puede borrar mientras tenga mascotas
            entity.HasOne(e => e.Duenno)
                .WithMany(d => d.Mascotas)
                .HasForeignKey(e => e.DuennoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Cita>(entity =>
        {
            entity.ToTable("Cita");
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Fecha).HasColumnType("datetime2(0)").IsRequired();
            entity.Property(e => e.Motivo).HasMaxLength(300).IsRequired();

            // Una mascota no puede tener dos citas a la misma fecha y hora
            entity.HasIndex(e => new { e.MascotaId, e.Fecha }, "IX_Cita_Mascota_Fecha").IsUnique();

            // El historial medico no se borra en cascada
            entity.HasOne(e => e.Mascota)
                .WithMany(m => m.Citas)
                .HasForeignKey(e => e.MascotaId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
