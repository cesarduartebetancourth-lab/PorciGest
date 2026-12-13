
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PorciGest.Data;
using PorciGest.Models;

namespace PorciGest.Controllers;

// Módulo de referencia: copia este patrón para los demás.
[Authorize(Roles = Roles.Todos)]
public class AnimalesController(AppDbContext db) : Controller
{
    // LISTADO Y FILTROS
    public async Task<IActionResult> Index(
        string? q,
        CategoriaAnimal? categoria,
        Sexo? sexo,
        EstadoAnimal? estado)
    {
        var query = db.Animales
            .Include(a => a.Corral)
            .AsQueryable();

        // Buscar por número de arete
        if (!string.IsNullOrWhiteSpace(q))
            query = query.Where(a => a.Arete.Contains(q));

        // Filtrar por categoría
        if (categoria.HasValue)
            query = query.Where(a => a.Categoria == categoria.Value);

        // Filtrar por sexo
        if (sexo.HasValue)
            query = query.Where(a => a.Sexo == sexo.Value);

        // Filtrar por estado sanitario
        if (estado.HasValue)
            query = query.Where(a => a.Estado == estado.Value);

        ViewBag.Q = q;
        ViewBag.Categoria = categoria;
        ViewBag.Sexo = sexo;
        ViewBag.Estado = estado;

        return View(await query
            .OrderBy(a => a.Arete)
            .ToListAsync());
    }

    // FICHA INDIVIDUAL DEL ANIMAL
    
public async Task<IActionResult> Details(int id)
{
    var animal = await db.Animales
        .Include(a => a.Corral)
        .Include(a => a.EventosSanitarios)
        .FirstOrDefaultAsync(a => a.Id == id);

    if (animal is null)
        return NotFound();

    animal.EventosSanitarios = animal.EventosSanitarios
        .OrderByDescending(e => e.Fecha)
        .ToList();

    return View(animal);
}


    // FORMULARIO PARA REGISTRAR ANIMAL
    public async Task<IActionResult> Create()
    {
        await Corrales();
        return View("Form", new Animal());
    }

    // GUARDAR NUEVO ANIMAL
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Animal m)
    {
        if (await db.Animales.AnyAsync(a => a.Arete == m.Arete))
        {
            ModelState.AddModelError(
                nameof(m.Arete),
                "Ya existe un animal con este arete.");
        }
        

        if (!ModelState.IsValid)
        {
            await Corrales();
            return View("Form", m);
        }

        db.Add(m);
        await db.SaveChangesAsync();

        TempData["ok"] = "Animal registrado.";
        return RedirectToAction(nameof(Index));
    }

    // CONSULTAR ANIMAL PARA EDITAR
    public async Task<IActionResult> Edit(int id)
    {
        var m = await db.Animales.FindAsync(id);

        if (m is null)
            return NotFound();

        await Corrales();
        return View("Form", m);
    }

    // ACTUALIZAR ANIMAL
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Animal m)
    {
        if (id != m.Id)
            return BadRequest();

        var existente = await db.Animales.FindAsync(id);

        if (existente is null)
            return NotFound();

        if (await db.Animales.AnyAsync(
            a => a.Arete == m.Arete && a.Id != id))
        {
            ModelState.AddModelError(
                nameof(m.Arete),
                "Ya existe un animal con este arete.");
        }

        // BLOQUEAR VENTA SI EXISTE UN PERÍODO DE RETIRO ACTIVO
        if (existente.Estado != EstadoAnimal.Vendido &&
            m.Estado == EstadoAnimal.Vendido)
        {
            var hoy = DateOnly.FromDateTime(DateTime.Today);

            var tieneRetiroActivo = await db.EventosSanitarios
                .AnyAsync(e =>
                    e.AnimalId == id &&
                    e.FechaRetiro.HasValue &&
                    e.FechaRetiro.Value >= hoy);

            if (tieneRetiroActivo)
            {
                ModelState.AddModelError(
                    nameof(m.Estado),
                    "No se puede marcar como vendido: este animal tiene un período de retiro sanitario vigente.");
            }
        }

        if (!ModelState.IsValid)
        {
            await Corrales();
            return View("Form", m);
        }

        // Actualizar únicamente los campos permitidos
        existente.Arete = m.Arete;
        existente.Categoria = m.Categoria;
        existente.Sexo = m.Sexo;
        existente.FechaNacimiento = m.FechaNacimiento;
        existente.PesoKg = m.PesoKg;
        existente.CorralId = m.CorralId;
        existente.Estado = m.Estado;
        existente.Raza = m.Raza;

        await db.SaveChangesAsync();

        TempData["ok"] = "Cambios guardados.";
        return RedirectToAction(nameof(Index));
    }

    // ELIMINAR ANIMAL
    [HttpPost, ValidateAntiForgeryToken]
    [Authorize(Roles = Roles.Admin + "," + Roles.Encargado)]
    public async Task<IActionResult> Delete(int id)
    {
        var m = await db.Animales.FindAsync(id);

        if (m is not null)
        {
            db.Remove(m);
            await db.SaveChangesAsync();
            TempData["ok"] = "Animal eliminado.";
        }

        return RedirectToAction(nameof(Index));
    }

    // CARGAR LISTA DE CORRALES
    private async Task Corrales()
    {
        ViewBag.Corrales = new SelectList(
            await db.Corrales.OrderBy(c => c.Nombre).ToListAsync(),
            "Id",
            "Nombre");
    }
}
