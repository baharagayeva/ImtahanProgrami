using ImtahanProgrami.Data;
using ImtahanProgrami.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ImtahanProgrami.Controllers;

public class SagirdlerController : Controller
{
    private readonly AppDbContext _context;

    public SagirdlerController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var sagirdler = await _context.Sagirdler
            .AsNoTracking()
            .ToListAsync();

        return View(sagirdler);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Sagird sagird)
    {
        if (!ModelState.IsValid)
            return View(sagird);

        var exists = await _context.Sagirdler
            .AnyAsync(x => x.Nomre == sagird.Nomre);

        if (exists)
        {
            ModelState.AddModelError(nameof(sagird.Nomre), "Bu şagird nömrəsi artıq mövcuddur.");
            return View(sagird);
        }

        _context.Sagirdler.Add(sagird);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var sagird = await _context.Sagirdler.FindAsync(id);

        if (sagird == null)
            return NotFound();

        return View(sagird);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Sagird sagird)
    {
        if (id != sagird.Nomre)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(sagird);

        _context.Sagirdler.Update(sagird);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var sagird = await _context.Sagirdler
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Nomre == id);

        if (sagird == null)
            return NotFound();

        return View(sagird);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var sagird = await _context.Sagirdler.FindAsync(id);

        if (sagird == null)
            return NotFound();

        _context.Sagirdler.Remove(sagird);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}