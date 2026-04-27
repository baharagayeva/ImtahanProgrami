using ImtahanProgrami.Data;
using ImtahanProgrami.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ImtahanProgrami.Controllers;

public class DerslerController : Controller
{
    private readonly AppDbContext _context;

    public DerslerController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var dersler = await _context.Dersler
            .AsNoTracking()
            .ToListAsync();

        return View(dersler);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Ders ders)
    {
        if (!ModelState.IsValid)
            return View(ders);

        var exists = await _context.Dersler
            .AnyAsync(x => x.DersKodu == ders.DersKodu);

        if (exists)
        {
            ModelState.AddModelError(nameof(ders.DersKodu), "Bu dərs kodu artıq mövcuddur.");
            return View(ders);
        }

        _context.Dersler.Add(ders);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return NotFound();

        var ders = await _context.Dersler.FindAsync(id);

        if (ders == null)
            return NotFound();

        return View(ders);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(string id, Ders ders)
    {
        if (id != ders.DersKodu)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(ders);

        _context.Dersler.Update(ders);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            return NotFound();

        var ders = await _context.Dersler
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.DersKodu == id);

        if (ders == null)
            return NotFound();

        return View(ders);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        var ders = await _context.Dersler.FindAsync(id);

        if (ders == null)
            return NotFound();

        _context.Dersler.Remove(ders);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }
}