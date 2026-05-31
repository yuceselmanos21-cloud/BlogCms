using BlogCms.Data;
using BlogCms.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BlogCms.Controllers;

public class YorumlarController : Controller
{
    private readonly ApplicationDbContext _context;

    public YorumlarController(ApplicationDbContext context)
    {
        _context = context;
    }

    private async Task PopulateMakaleDropdown(int? selectedId = null)
    {
        var makaleler = await _context.Makaleler
            .OrderByDescending(m => m.YayinTarihi)
            .Select(m => new { m.Id, m.Baslik })
            .ToListAsync();

        ViewBag.MakaleId = new SelectList(makaleler, "Id", "Baslik", selectedId);
    }

    public async Task<IActionResult> Index()
    {
        var yorumlar = await _context.Yorumlar
            .Include(y => y.Makale)
            .OrderByDescending(y => y.Tarih)
            .ToListAsync();

        return View(yorumlar);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
            return NotFound();

        var yorum = await _context.Yorumlar
            .Include(y => y.Makale)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (yorum == null)
            return NotFound();

        return View(yorum);
    }

    public async Task<IActionResult> Create(int? makaleId)
    {
        if (!await _context.Makaleler.AnyAsync())
        {
            TempData["Hata"] = "Yorum eklemek için önce en az bir makale oluşturmalısınız.";
            return RedirectToAction(nameof(Index));
        }

        await PopulateMakaleDropdown(makaleId);
        var model = new Yorum();
        if (makaleId.HasValue)
            model.MakaleId = makaleId.Value;
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,YorumcuAdi,Metin,Tarih,MakaleId")] Yorum yorum)
    {
        if (ModelState.IsValid)
        {
            _context.Add(yorum);
            await _context.SaveChangesAsync();
            TempData["Mesaj"] = "Yorum eklendi.";
            return RedirectToAction(nameof(Index));
        }
        await PopulateMakaleDropdown(yorum.MakaleId);
        return View(yorum);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
            return NotFound();

        var yorum = await _context.Yorumlar.FindAsync(id);
        if (yorum == null)
            return NotFound();

        await PopulateMakaleDropdown(yorum.MakaleId);
        return View(yorum);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,YorumcuAdi,Metin,Tarih,MakaleId")] Yorum yorum)
    {
        if (id != yorum.Id)
            return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(yorum);
                await _context.SaveChangesAsync();
                TempData["Mesaj"] = "Yorum güncellendi.";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Yorumlar.AnyAsync(e => e.Id == yorum.Id))
                    return NotFound();
                throw;
            }
            return RedirectToAction(nameof(Index));
        }
        await PopulateMakaleDropdown(yorum.MakaleId);
        return View(yorum);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
            return NotFound();

        var yorum = await _context.Yorumlar
            .Include(y => y.Makale)
            .FirstOrDefaultAsync(m => m.Id == id);

        if (yorum == null)
            return NotFound();

        return View(yorum);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var yorum = await _context.Yorumlar.FindAsync(id);
        if (yorum != null)
        {
            _context.Yorumlar.Remove(yorum);
            await _context.SaveChangesAsync();
            TempData["Mesaj"] = "Yorum silindi.";
        }
        return RedirectToAction(nameof(Index));
    }
}
