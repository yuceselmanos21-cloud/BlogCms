using BlogCms.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlogCms.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.Baslik = "Blog CMS - Ana Sayfa";
        ViewBag.YazarSayisi = await _context.Yazarlar.CountAsync();
        ViewBag.MakaleSayisi = await _context.Makaleler.CountAsync();
        ViewBag.YorumSayisi = await _context.Yorumlar.CountAsync();

        var sonMakaleler = await _context.Makaleler
            .Include(m => m.Yazar)
            .OrderByDescending(m => m.YayinTarihi)
            .Take(5)
            .ToListAsync();

        return View(sonMakaleler);
    }

    public IActionResult Error()
    {
        return View();
    }
}
