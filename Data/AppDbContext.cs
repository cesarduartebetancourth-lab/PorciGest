using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PorciGest.Models;
namespace PorciGest.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext(options)
{
    public DbSet<Corral> Corrales => Set<Corral>();
    public DbSet<Animal> Animales => Set<Animal>();
    public DbSet<EventoSanitario> EventosSanitarios => Set<EventoSanitario>();
    public DbSet<Producto> Productos => Set<Producto>();
    public DbSet<MovimientoInventario> Movimientos => Set<MovimientoInventario>();
    public DbSet<Racion> Raciones => Set<Racion>();
    public DbSet<Servicio> Servicios => Set<Servicio>();
    public DbSet<Parto> Partos => Set<Parto>();
    public DbSet<Costo> Costos => Set<Costo>();
    public DbSet<Alerta> Alertas => Set<Alerta>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);
        b.Entity<Animal>().HasIndex(a => a.Arete).IsUnique();
        b.Entity<Servicio>().HasOne(s => s.Hembra).WithMany().HasForeignKey(s => s.HembraId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Servicio>().HasOne(s => s.Macho).WithMany().HasForeignKey(s => s.MachoId).OnDelete(DeleteBehavior.Restrict);
    }
}

public static class SeedData
{
    public static async Task InicializarAsync(IServiceProvider sp)
    {
        var roles = sp.GetRequiredService<RoleManager<IdentityRole>>();
        var users = sp.GetRequiredService<UserManager<IdentityUser>>();
        foreach (var r in Roles.Lista)
            if (!await roles.RoleExistsAsync(r)) await roles.CreateAsync(new IdentityRole(r));

        const string email = "admin@porcigest.local";
        if (await users.FindByEmailAsync(email) is null)
        {
            var u = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            await users.CreateAsync(u, "Admin123!"); // CAMBIAR después del primer ingreso
            await users.AddToRoleAsync(u, Roles.Admin);
        }
    }
}
