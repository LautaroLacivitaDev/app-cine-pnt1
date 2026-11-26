using AppCine.Models;
using Microsoft.EntityFrameworkCore;

namespace AppCine.Data;

public class CineContext(DbContextOptions<CineContext> options) : DbContext(options)
{
    public DbSet<Persona> Personas => Set<Persona>();
    public DbSet<Actor> Actores => Set<Actor>();
    public DbSet<Director> Directores => Set<Director>();
    public DbSet<Reparto> Repartos => Set<Reparto>();
    public DbSet<Pelicula> Peliculas => Set<Pelicula>();
    public DbSet<Genero> Generos => Set<Genero>();
    public DbSet<Distribuidora> Distribuidoras => Set<Distribuidora>();
    public DbSet<Sede> Sedes => Set<Sede>();
    public DbSet<Sala> Salas => Set<Sala>();
    public DbSet<Funcion> Funciones => Set<Funcion>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Compra> Compras => Set<Compra>();
    public DbSet<Entrada> Entradas => Set<Entrada>();
    public DbSet<ProductoCandy> ProductosCandy => Set<ProductoCandy>();
    public DbSet<ItemCandy> ItemsCandy => Set<ItemCandy>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // TPH: Actor y Director comparten la tabla Personas con la columna Discriminator.
        modelBuilder.Entity<Persona>().ToTable("Personas")
            .HasDiscriminator<string>("Discriminator")
            .HasValue<Actor>(nameof(Actor))
            .HasValue<Director>(nameof(Director));

        modelBuilder.Entity<Pelicula>()
            .HasMany(p => p.Generos)
            .WithMany(g => g.Peliculas)
            .UsingEntity("PeliculaGenero",
                r => r.HasOne(typeof(Genero)).WithMany().HasForeignKey("GeneroId"),
                l => l.HasOne(typeof(Pelicula)).WithMany().HasForeignKey("PeliculaId"),
                j => j.HasData(DatosDeEjemplo.PeliculaGeneros));

        modelBuilder.Entity<Reparto>().HasIndex(r => new { r.PeliculaId, r.ActorId }).IsUnique();
        modelBuilder.Entity<Genero>().HasIndex(g => g.Nombre).IsUnique();
        modelBuilder.Entity<Funcion>().HasIndex(f => new { f.SalaId, f.FechaHora });
        modelBuilder.Entity<Funcion>().HasIndex(f => f.FechaHora);
        modelBuilder.Entity<Funcion>().Property(f => f.Precio).HasPrecision(12, 2);

        // Fase 2: una butaca de una función se vende una sola vez, aunque dos personas compren a la vez.
        modelBuilder.Entity<Entrada>().HasIndex(e => new { e.FuncionId, e.Fila, e.Butaca }).IsUnique();
        modelBuilder.Entity<Entrada>().Property(e => e.Precio).HasPrecision(12, 2);
        modelBuilder.Entity<Compra>().Property(c => c.Total).HasPrecision(12, 2);
        modelBuilder.Entity<Compra>().HasIndex(c => new { c.UsuarioId, c.FechaHora });

        modelBuilder.Entity<ProductoCandy>().HasIndex(p => p.Nombre).IsUnique();
        modelBuilder.Entity<ProductoCandy>().Property(p => p.Precio).HasPrecision(12, 2);
        modelBuilder.Entity<ProductoCandy>().Property(p => p.Activo).HasDefaultValue(true).HasSentinel(true);
        modelBuilder.Entity<ItemCandy>().Property(i => i.PrecioUnitario).HasPrecision(12, 2);

        modelBuilder.Entity<ProductoCandy>().HasData(
            new ProductoCandy { Id = 1, Nombre = "Pochoclos chicos", Precio = 1500 },
            new ProductoCandy { Id = 2, Nombre = "Pochoclos grandes", Precio = 2500 },
            new ProductoCandy { Id = 3, Nombre = "Gaseosa 500 ml", Precio = 1200 },
            new ProductoCandy { Id = 4, Nombre = "Combo pochoclos + gaseosa", Precio = 3200 },
            new ProductoCandy { Id = 5, Nombre = "Nachos con queso", Precio = 2000 });

        // Usuario pasa a tener baja lógica. Los usuarios que ya están en la base arrancan activos
        // (valor por defecto de la columna). El "sentinel" true le dice a EF que un false sí hay que guardarlo.
        modelBuilder.Entity<Usuario>().Property(u => u.Activo).HasDefaultValue(true).HasSentinel(true);

        // Baja lógica: nada se borra en cascada (además SQL Server rechaza los caminos múltiples de cascada).
        foreach (var fk in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
        {
            if (fk.DeclaringEntityType.Name != "PeliculaGenero")
            {
                fk.DeleteBehavior = DeleteBehavior.Restrict;
            }
        }

        DatosDeEjemplo.Cargar(modelBuilder);
    }
}
