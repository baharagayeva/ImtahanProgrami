using ImtahanProgrami.Data;
using ImtahanProgrami.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ImtahanProgrami.Controllers;

public class ImtahanlarController : Controller
{
    private readonly AppDbContext _context;

    public ImtahanlarController(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var imtahanlar = await _context.Imtahanlar
            .AsNoTracking()
            .Include(x => x.Ders)
            .Include(x => x.Sagird)
            .ToListAsync();

        return View(imtahanlar);
    }

    public async Task<IActionResult> Create()
    {
        await LoadDropdownsAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Imtahan imtahan)
    {
        if (!ModelState.IsValid)
        {
            await LoadDropdownsAsync();
            return View(imtahan);
        }

        var dersExists = await _context.Dersler
            .AnyAsync(x => x.DersKodu == imtahan.DersKodu);

        if (!dersExists)
        {
            ModelState.AddModelError(nameof(imtahan.DersKodu), "Seçilmiş dərs mövcud deyil.");
            await LoadDropdownsAsync();
            return View(imtahan);
        }

        var sagirdExists = await _context.Sagirdler
            .AnyAsync(x => x.Nomre == imtahan.SagirdNomresi);

        if (!sagirdExists)
        {
            ModelState.AddModelError(nameof(imtahan.SagirdNomresi), "Seçilmiş şagird mövcud deyil.");
            await LoadDropdownsAsync();
            return View(imtahan);
        }

        _context.Imtahanlar.Add(imtahan);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var imtahan = await _context.Imtahanlar.FindAsync(id);

        if (imtahan == null)
            return NotFound();

        await LoadDropdownsAsync();
        return View(imtahan);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Imtahan imtahan)
    {
        if (id != imtahan.Id)
            return BadRequest();

        if (!ModelState.IsValid)
        {
            await LoadDropdownsAsync();
            return View(imtahan);
        }

        _context.Imtahanlar.Update(imtahan);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var imtahan = await _context.Imtahanlar
            .AsNoTracking()
            .Include(x => x.Ders)
            .Include(x => x.Sagird)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (imtahan == null)
            return NotFound();

        return View(imtahan);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var imtahan = await _context.Imtahanlar.FindAsync(id);

        if (imtahan == null)
            return NotFound();

        _context.Imtahanlar.Remove(imtahan);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadDropdownsAsync()
    {
        ViewBag.Dersler = new SelectList(
            await _context.Dersler.AsNoTracking().ToListAsync(),
            "DersKodu",
            "DersAdi"
        );

        ViewBag.Sagirdler = new SelectList(
            await _context.Sagirdler.AsNoTracking().ToListAsync(),
            "Nomre",
            "Ad"
        );
    }
}