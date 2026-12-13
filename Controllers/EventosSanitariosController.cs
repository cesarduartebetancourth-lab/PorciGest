
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PorciGest.Data;
using PorciGest.Models;

namespace PorciGest.Controllers;

[Authorize(Roles = Roles.Admin + "," + Roles.Veterinario)]
public class EventosSanitariosController(AppDbContext db) : Controller
{
    // CONSULTAR HISTORIAL SANITARIO
    public async Task<IActionResult> Index(int? animalId)
    {
        var query = db.EventosSanitarios
            .Include(e => e.Animal)
            .AsQueryable();

        if (animalId.HasValue)
            query = query.Where(e => e.AnimalId == animalId.Value);

        ViewBag.AnimalId = animalId;

        return View(await query
            .OrderByDescending(e => e.Fecha)
            .ToListAsync());
    }

    // FORMULARIO PARA REGISTRAR EVENTO
    public async Task<IActionResult> Create(int animalId)
    {
        var animal = await db.Animales
            .FirstOrDefaultAsync(a => a.Id == animalId);

        if (animal is null)
            return NotFound();

        var evento = new EventoSanitario
        {
            AnimalId = animalId,
            Fecha = DateOnly.FromDateTime(DateTime.Today)
        };

        return View("Form", evento);
    }

    // GUARDAR EVENTO SANITARIO
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EventoSanitario m)
    {
        var animalExiste = await db.Animales
            .AnyAsync(a => a.Id == m.AnimalId);

        if (!animalExiste)
            return NotFound();

        if (!ModelState.IsValid)
            return View("Form", m);

        // Guardar automáticamente el usuario que registra
        m.RegistradoPor = User.Identity?.Name;

        db.EventosSanitarios.Add(m);

        await db.SaveChangesAsync();

        TempData["ok"] = "Evento sanitario registrado.";

        return RedirectToAction(
            nameof(Index),
            new { animalId = m.AnimalId });
    }
}
