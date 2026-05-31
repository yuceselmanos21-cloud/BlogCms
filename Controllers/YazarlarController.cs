using BlogCms.Data;
using BlogCms.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlogCms.Controllers;

public class YazarlarController : Controller
{
    private readonly ApplicationDbContext _context;

    public YazarlarController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var yazarlar = await _context.Yazarlar
            .Include(y => y.Makaleler)
            .OrderBy(y => y.Soyad)
            .ThenBy(y => y.Ad)
            .ToListAsync();

        return View(yazarlar);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
            return NotFound();

        var yazar = await _context.Yazarlar
            .Include(y => y.Makaleler)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (yazar == null)
            return NotFound();

        return View(yazar);
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Ad,Soyad,Email,Biyografi")] Yazar yazar)
    {
        if (ModelState.IsValid)
        {
            _context.Add(yazar);
            await _context.SaveChangesAsync();
            TempData["Mesaj"] = "Yazar başarıyla eklendi.";
            return RedirectToAction(nameof(Index));
        }
        return View(yazar);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var yazar = await _context.Yazarlar.FindAsync(id);
        if (yazar == null)
            return NotFound();

        return View(yazar);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Ad,Soyad,Email,Biyografi")] Yazar yazar)
    {
        if (id != yazar.Id)
            return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(yazar);
                await _context.SaveChangesAsync();
                TempData["Mesaj"] = "Yazar güncellendi.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Yazarlar.AnyAsync(e => e.Id == yazar.Id))
                    return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        return View(yazar);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var yazar = await _context.Yazarlar
            .Include(y => y.Makaleler)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (yazar == null)
            return NotFound();

        return View(yazar);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var yazar = await _context.Yazarlar
            .Include(y => y.Makaleler)
            .FirstOrDefaultAsync(y => y.Id == id);

        if (yazar == null)
            return NotFound();

        if (yazar.Makaleler.Any())
        {
            TempData["Hata"] = "Bu yazara ait makaleler var. Önce makaleleri silin veya başka yazara taşıyın.";
            return RedirectToAction(nameof(Delete), new { id });
        }

        _context.Yazarlar.Remove(yazar);
        await _context.SaveChangesAsync();
        TempData["Mesaj"] = "Yazar silindi.";
        return RedirectToAction(nameof(Index));
    }
}
