using BlogCms.Data;
using BlogCms.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BlogCms.Controllers;

public class MakalelerController : Controller
{
    private readonly ApplicationDbContext _context;

    public MakalelerController(ApplicationDbContext context)
    {
        _context = context;
    }

    private async Task PopulateYazarDropdown(int? selectedId = null)
    {
        var yazarlar = await _context.Yazarlar
            .OrderBy(y => y.Soyad)
            .Select(y => new { y.Id, AdSoyad = y.Ad + " " + y.Soyad })
            .ToListAsync();

        ViewBag.YazarId = new SelectList(yazarlar, "Id", "AdSoyad", selectedId);
    }

    public async Task<IActionResult> Index()
    {
        ViewData["Subtitle"] = "Tüm makaleler LINQ ile yazar ve yorum sayılarıyla listelenir.";

        var makaleler = await _context.Makaleler
            .Include(m => m.Yazar)
            .Include(m => m.Yorumlar)
            .OrderByDescending(m => m.YayinTarihi)
            .ToListAsync();

        return View(makaleler);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
            return NotFound();

        var makale = await _context.Makaleler
            .Include(m => m.Yazar)
            .Include(m => m.Yorumlar)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (makale == null)
            return NotFound();

        return View(makale);
    }

    public async Task<IActionResult> Create()
    {
        if (!await _context.Yazarlar.AnyAsync())
        {
            TempData["Hata"] = "Makale eklemek için önce en az bir yazar oluşturmalısınız.";
            return RedirectToAction(nameof(Index));
        }

        await PopulateYazarDropdown();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Baslik,Icerik,YayinTarihi,YazarId")] Makale makale)
    {
        if (ModelState.IsValid)
        {
            _context.Add(makale);
            await _context.SaveChangesAsync();
            TempData["Mesaj"] = "Makale eklendi.";
            return RedirectToAction(nameof(Index));
        }
        await PopulateYazarDropdown(makale.YazarId);
        return View(makale);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var makale = await _context.Makaleler.FindAsync(id);
        if (makale == null)
            return NotFound();

        await PopulateYazarDropdown(makale.YazarId);
        return View(makale);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Baslik,Icerik,YayinTarihi,YazarId")] Makale makale)
    {
        if (id != makale.Id)
            return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(makale);
                await _context.SaveChangesAsync();
                TempData["Mesaj"] = "Makale güncellendi.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Makaleler.AnyAsync(e => e.Id == makale.Id))
                    return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        await PopulateYazarDropdown(makale.YazarId);
        return View(makale);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var makale = await _context.Makaleler
            .Include(m => m.Yazar)
            .Include(m => m.Yorumlar)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (makale == null)
            return NotFound();

        return View(makale);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var makale = await _context.Makaleler.FindAsync(id);
        if (makale != null)
        {
            _context.Makaleler.Remove(makale);
            await _context.SaveChangesAsync();
            TempData["Mesaj"] = "Makale silindi (bağlı yorumlar da silinir).";
        }
        return RedirectToAction(nameof(Index));
    }
}
