using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TurnuvaOtomasyon.Models;
using TurnuvaOtomasyon.Services;

namespace TurnuvaOtomasyon.Controllers;

[AllowAnonymous]
public class HomeController : Controller
{
    private readonly TurnuvaContext _context;
    private readonly AiAnalizService _aiService;

    public HomeController(TurnuvaContext context, AiAnalizService aiService)
    {
        _context = context;
        _aiService = aiService;
    }

    public async Task<IActionResult> Index()
    {
        var aktifTurnuva = await _context.Turnuvalar
            .Where(t => t.Durum == 1)
            .OrderByDescending(t => t.BaslangicTarihi)
            .FirstOrDefaultAsync();

        ViewBag.AktifTurnuvaAdi = aktifTurnuva?.TurnuvaAdi ?? "Amatör Futbol Turnuvası";
        ViewBag.AktifTurnuvaSezon = aktifTurnuva?.Sezon ?? DateTime.Now.Year.ToString();

        ViewBag.TurnuvaSayisi = await _context.Turnuvalar.CountAsync(t => t.Durum == 1);
        ViewBag.TakimSayisi = await _context.Takimlar.CountAsync(t => t.Durum == 1);
        ViewBag.OyuncuSayisi = await _context.Oyuncular.CountAsync(o => o.Durum >= 0 && o.Takim != null && o.Takim.Durum == 1);
        ViewBag.OynananMacSayisi = await _context.Maclar.CountAsync(m => m.Durum == 1 && m.OynandiMi == 1);

        var yaklasanMaclar = await _context.Maclar
            .Include(m => m.Turnuva)
            .Include(m => m.EvSahibiTakim)
            .Include(m => m.DeplasmanTakim)
            .Where(m => m.Durum == 1 && m.OynandiMi == 0)
            .OrderBy(m => m.MacTarihi)
            .Take(4)
            .ToListAsync();

        var sonMaclar = await _context.Maclar
            .Include(m => m.Turnuva)
            .Include(m => m.EvSahibiTakim)
            .Include(m => m.DeplasmanTakim)
            .Where(m => m.Durum == 1 && m.OynandiMi == 1)
            .OrderByDescending(m => m.MacTarihi)
            .Take(4)
            .ToListAsync();

        ViewBag.YaklasanMaclar = yaklasanMaclar;
        ViewBag.SonMaclar = sonMaclar;
        ViewBag.AiTurnuvaAnaliz = await _aiService.TurnuvaAnaliziOlusturAsync();

        return View();
    }

    public IActionResult IdealKadro()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
