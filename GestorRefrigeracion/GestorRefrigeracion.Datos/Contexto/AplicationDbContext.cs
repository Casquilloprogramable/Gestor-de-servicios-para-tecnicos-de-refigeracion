
using Microsoft.EntityFrameworkCore;
using GestorRefrigeracion.Modelos;

namespace GestorRefrigeracion.Datos.Contexto;

public class AplicacionDbContext : DbContext
{
    public AplicacionDbContext(DbContextOptions<AplicacionDbContext> options)
        : base(options)
    {
    }

    // Tablas de la base de datos
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Tecnico> Tecnicos { get; set; }
    public DbSet<Equipo> Equipos { get; set; }
    public DbSet<Servicio> Servicios { get; set; }
    public DbSet<Visita> Visitas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Herencia: Persona, Cliente y Tecnico
        modelBuilder.Entity<Persona>().UseTptMappingStrategy();

        modelBuilder.Entity<Persona>().ToTable("Personas");
        modelBuilder.Entity<Cliente>().ToTable("Clientes");
        modelBuilder.Entity<Tecnico>().ToTable("Tecnicos");

        // Relación Cliente - Equipo
        modelBuilder.Entity<Equipo>()
            .HasOne<Cliente>()
            .WithMany()
            .HasForeignKey(e => e.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relación Equipo - Servicio
        modelBuilder.Entity<Servicio>()
            .HasOne<Equipo>()
            .WithMany()
            .HasForeignKey(s => s.EquipoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relación Tecnico - Servicio
        modelBuilder.Entity<Servicio>()
            .HasOne<Tecnico>()
            .WithMany()
            .HasForeignKey(s => s.TecnicoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relación Servicio - Visita
        modelBuilder.Entity<Visita>()
            .HasOne<Servicio>()
            .WithMany()
            .HasForeignKey(v => v.ServicioId)
            .OnDelete(DeleteBehavior.Cascade);

        // Precisión de los costos
        modelBuilder.Entity<Servicio>()
            .Property(s => s.Costo)
            .HasPrecision(12, 2);
    }
}
