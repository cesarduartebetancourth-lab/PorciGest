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
        {
            if (!await roles.RoleExistsAsync(r))
            {
                var roleResult = await roles.CreateAsync(new IdentityRole(r));

                if (!roleResult.Succeeded)
                    throw new InvalidOperationException(
                        "No se pudo crear el rol: " + r);
            }
        }

        const string email = "admin@porcigest.local";

        var admin = await users.FindByEmailAsync(email);

        if (admin is null)
        {
            var password = Environment.GetEnvironmentVariable(
                "PORCIGEST_ADMIN_PASSWORD");

            if (string.IsNullOrWhiteSpace(password))
                throw new InvalidOperationException(
                    "Falta configurar PORCIGEST_ADMIN_PASSWORD.");

            admin = new IdentityUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true
            };

            var createResult = await users.CreateAsync(admin, password);

            if (!createResult.Succeeded)
                throw new InvalidOperationException(
                    "No se pudo crear el administrador: " +
                    string.Join("; ", createResult.Errors.Select(e => e.Description)));
        }

        if (!await users.IsInRoleAsync(admin, Roles.Admin))
        {
            var roleResult = await users.AddToRoleAsync(admin, Roles.Admin);

            if (!roleResult.Succeeded)
                throw new InvalidOperationException(
                    "No se pudo asignar el rol de administrador.");
        }
    }
}
