using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PorciGest.Data;
using PorciGest.Models;
namespace PorciGest.Controllers;

[Authorize]
public class HomeController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var hoy = DateOnly.FromDateTime(DateTime.Today);
        ViewBag.Activos = await db.Animales.CountAsync(a => a.Estado != EstadoAnimal.Vendido && a.Estado != EstadoAnimal.Muerto);
        ViewBag.BajoMinimo = await db.Productos.CountAsync(p => p.Existencia < p.Minimo);
        ViewBag.Partos = await db.Servicios.CountAsync(s => s.Estado == EstadoServicio.Gestante
            && s.FechaPartoEstimada >= hoy && s.FechaPartoEstimada <= hoy.AddDays(15));
        var alertas = await db.Alertas.Where(a => !a.Completada && a.FechaLimite <= hoy.AddDays(7))
            .OrderBy(a => a.FechaLimite).Take(8).ToListAsync();
        return View(alertas);
    }
}
