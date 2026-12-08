using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TurnuvaOtomasyon.Models;
using TurnuvaOtomasyon.Services;

namespace TurnuvaOtomasyon.Controllers;

public class MacController : Controller
{
    private readonly TurnuvaContext _context;
    private readonly AiAnalizService _aiService;

    public MacController(TurnuvaContext context, AiAnalizService aiService)
    {
        _context = context;
        _aiService = aiService;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Index(int? turnuvaId)
    {
        var query = _context.Maclar
            .Include(m => m.Turnuva)
            .Include(m => m.EvSahibiTakim)
            .Include(m => m.DeplasmanTakim)
            .Where(m => m.Durum == 1)
            .AsQueryable();

        if (turnuvaId.HasValue && turnuvaId.Value > 0)
        {
            query = query.Where(m => m.TurnuvaId == turnuvaId.Value);
        }

        var maclar = await query
            .OrderByDescending(m => m.MacTarihi)
            .ToListAsync();

        ViewBag.Turnuvalar = new SelectList(
            await _context.Turnuvalar.Where(t => t.Durum == 1).ToListAsync(),
            "TurnuvaId", "TurnuvaAdi", turnuvaId);
        ViewData["TurnuvaIdFilter"] = turnuvaId;

        return View(maclar);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var mac = await _context.Maclar
            .Include(m => m.Turnuva)
            .Include(m => m.EvSahibiTakim)
            .Include(m => m.DeplasmanTakim)
            .Include(m => m.Performanslar.Where(p => p.Durum == 1))
                .ThenInclude(p => p.Oyuncu)
                    .ThenInclude(o => o!.Takim)
            .FirstOrDefaultAsync(m => m.MacId == id && m.Durum == 1);

        if (mac == null) return NotFound();

        var aktifPerformanslar = mac.Performanslar
            .Where(p => p.Durum == 1 && p.Oyuncu != null && p.Oyuncu.Durum >= 0)
            .OrderByDescending(p => p.Reyting)
            .ToList();

        var evSahibiPerformanslar = aktifPerformanslar
            .Where(p => p.Oyuncu!.TakimId == mac.EvSahibiTakimId)
            .ToList();

        var deplasmanPerformanslar = aktifPerformanslar
            .Where(p => p.Oyuncu!.TakimId == mac.DeplasmanTakimId)
            .ToList();

        var motm = aktifPerformanslar.FirstOrDefault();

        ViewBag.EvSahibiPerformanslar = evSahibiPerformanslar;
        ViewBag.DeplasmanPerformanslar = deplasmanPerformanslar;
        ViewBag.Motm = motm;

        // Admin hızlı performans girişi için iki takımın oyuncuları
        var macOyunculari = await _context.Oyuncular
            .Include(o => o.Takim)
            .Where(o => o.Durum >= 0 && (o.TakimId == mac.EvSahibiTakimId || o.TakimId == mac.DeplasmanTakimId))
            .OrderBy(o => o.TakimId)
            .ThenBy(o => o.FormaNo)
            .Select(o => new
            {
                o.OyuncuId,
                AdSoyad = $"{(o.Takim != null ? o.Takim.TakimAdi : "")} - #{o.FormaNo} {o.Ad} {o.Soyad}"
            })
            .ToListAsync();

        ViewBag.MacOyunculari = new SelectList(macOyunculari, "OyuncuId", "AdSoyad");

        if (mac.OynandiMi == 0)
        {
            ViewBag.AiTahmin = await _aiService.TahminOlusturAsync(id);
        }

        return View(mac);
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<JsonResult> AiRaporOlustur(int id)
    {
        var rapor = await _aiService.MacRaporuOlusturAsync(id);
        if (rapor == null)
        {
            return Json(new { success = false, message = "Bu maç için AI raporu oluşturulamadı (maç oynanmamış olabilir)." });
        }

        return Json(new
        {
            success = true,
            spikerOzeti = rapor.SpikerOzeti,
            instagramMetni = rapor.InstagramMetni,
            motorKaynagi = rapor.MotorKaynagi
        });
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PerformansKaydet(int macId, int oyuncuId, int gol, int asist, string reyting, int sariKart, int kirmiziKart)
    {
        var mac = await _context.Maclar.FirstOrDefaultAsync(m => m.MacId == macId && m.Durum == 1);
        var oyuncu = await _context.Oyuncular.FirstOrDefaultAsync(o => o.OyuncuId == oyuncuId && o.Durum >= 0);

        if (mac == null || oyuncu == null)
        {
            TempData["Error"] = "Geçersiz maç veya oyuncu seçimi.";
            return RedirectToAction(nameof(Details), new { id = macId });
        }

        // tr-TR / en-US ondalık ayracı farkını (7.5 / 7,5) güvenli parse et
        double parsedReyting = 6.5;
        if (!string.IsNullOrWhiteSpace(reyting))
        {
            double.TryParse(reyting.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out parsedReyting);
        }

        // Değerleri güvenli aralığa çek
        gol = Math.Max(0, gol);
        asist = Math.Max(0, asist);
        parsedReyting = Math.Clamp(parsedReyting, 1.0, 10.0);
        sariKart = Math.Clamp(sariKart, 0, 2);
        kirmiziKart = Math.Clamp(kirmiziKart, 0, 1);

        bool ciftSaridanKirmizi = false;
        if (sariKart == 2)
        {
            kirmiziKart = 1;
            ciftSaridanKirmizi = true;
        }

        var mevcut = await _context.MacPerformanslar
            .FirstOrDefaultAsync(p => p.MacId == macId && p.OyuncuId == oyuncuId && p.Durum == 1);

        if (mevcut != null)
        {
            mevcut.Gol = gol;
            mevcut.Asist = asist;
            mevcut.Reyting = Math.Round(parsedReyting, 1);
            mevcut.SariKart = sariKart;
            mevcut.KirmiziKart = kirmiziKart;
        }
        else
        {
            var yeni = new MacPerformans
            {
                MacId = macId,
                OyuncuId = oyuncuId,
                Gol = gol,
                Asist = asist,
                Reyting = Math.Round(parsedReyting, 1),
                SariKart = sariKart,
                KirmiziKart = kirmiziKart,
                Durum = 1
            };
            _context.MacPerformanslar.Add(yeni);
        }

        await _context.SaveChangesAsync();

        // Oyuncunun toplam Gol/Asist senkronizasyonu ve Kart/Ceza kuralı
        bool cezaUygulandi = await SyncOyuncuIstatistikVeCezaAsync(oyuncuId, kirmiziKart == 1);

        if (ciftSaridanKirmizi)
        {
            TempData["Warning"] = $"2. Sarıdan Kırmızı Kart! {oyuncu.Ad} {oyuncu.Soyad} otomatik olarak Cezalı / Sakat durumuna alındı.";
        }
        else if (cezaUygulandi)
        {
            TempData["Warning"] = $"{oyuncu.Ad} {oyuncu.Soyad} kart sınırı (Kırmızı Kart veya toplam 3 Sarı Kart) nedeniyle otomatik olarak Cezalı / Sakat durumuna alındı.";
        }
        else
        {
            TempData["Success"] = $"{oyuncu.Ad} {oyuncu.Soyad} için maç performansı kaydedildi ve oyuncu istatistikleri güncellendi.";
        }

        return RedirectToAction(nameof(Details), new { id = macId });
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PerformansSil(int id, int macId)
    {
        var perf = await _context.MacPerformanslar.FindAsync(id);
        if (perf != null)
        {
            perf.Durum = 0; // Soft Delete
            await _context.SaveChangesAsync();
            await SyncOyuncuIstatistikVeCezaAsync(perf.OyuncuId, false);
            TempData["Success"] = "Performans kaydı silindi ve oyuncu istatistikleri yeniden senkronize edildi.";
        }
        return RedirectToAction(nameof(Details), new { id = macId });
    }

    private async Task<bool> SyncOyuncuIstatistikVeCezaAsync(int oyuncuId, bool buMactaKirmiziGordu)
    {
        var oyuncu = await _context.Oyuncular.FindAsync(oyuncuId);
        if (oyuncu == null || oyuncu.Durum < 0) return false;

        var aktifPerformanslar = await _context.MacPerformanslar
            .Include(p => p.Mac)
            .Where(p => p.OyuncuId == oyuncuId && p.Durum == 1 && p.Mac != null && p.Mac.Durum == 1)
            .ToListAsync();

        oyuncu.GolSayisi = aktifPerformanslar.Sum(p => p.Gol);
        oyuncu.AsistSayisi = aktifPerformanslar.Sum(p => p.Asist);

        int toplamSariKart = aktifPerformanslar.Sum(p => p.SariKart);
        bool cezaUygulandi = false;

        if (buMactaKirmiziGordu || toplamSariKart >= 3)
        {
            oyuncu.Durum = 0; // Cezalı / Sakat
            cezaUygulandi = true;
        }

        await _context.SaveChangesAsync();
        return cezaUygulandi;
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await PopulateDropdownsAsync();
        return View(new Mac { MacTarihi = DateTime.Now.Date.AddHours(19), OynandiMi = 0 });
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Mac mac)
    {
        if (mac.EvSahibiTakimId == mac.DeplasmanTakimId)
        {
            ModelState.AddModelError("DeplasmanTakimId", "Ev sahibi ve deplasman takımı aynı olamaz.");
        }

        if (mac.OynandiMi == 1 && (!mac.EvSahibiSkor.HasValue || !mac.DeplasmanSkor.HasValue))
        {
            ModelState.AddModelError("", "Oynandı olarak işaretlenen maç için skor girilmelidir.");
        }

        if (ModelState.IsValid)
        {
            if (mac.OynandiMi == 0)
            {
                mac.EvSahibiSkor = null;
                mac.DeplasmanSkor = null;
            }
            mac.Durum = 1;
            _context.Maclar.Add(mac);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Maç fikstüre eklendi.";
            return RedirectToAction(nameof(Index));
        }

        await PopulateDropdownsAsync(mac.TurnuvaId, mac.EvSahibiTakimId, mac.DeplasmanTakimId);
        return View(mac);
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var mac = await _context.Maclar.FirstOrDefaultAsync(m => m.MacId == id && m.Durum == 1);
        if (mac == null) return NotFound();

        await PopulateDropdownsAsync(mac.TurnuvaId, mac.EvSahibiTakimId, mac.DeplasmanTakimId);
        return View(mac);
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Mac mac)
    {
        if (id != mac.MacId) return NotFound();

        if (mac.EvSahibiTakimId == mac.DeplasmanTakimId)
        {
            ModelState.AddModelError("DeplasmanTakimId", "Ev sahibi ve deplasman takımı aynı olamaz.");
        }

        if (mac.OynandiMi == 1 && (!mac.EvSahibiSkor.HasValue || !mac.DeplasmanSkor.HasValue))
        {
            ModelState.AddModelError("", "Oynandı olarak işaretlenen maç için skor girilmelidir.");
        }

        if (ModelState.IsValid)
        {
            var mevcut = await _context.Maclar.FindAsync(id);
            if (mevcut == null || mevcut.Durum == 0) return NotFound();

            mevcut.TurnuvaId = mac.TurnuvaId;
            mevcut.EvSahibiTakimId = mac.EvSahibiTakimId;
            mevcut.DeplasmanTakimId = mac.DeplasmanTakimId;
            mevcut.MacTarihi = mac.MacTarihi;
            mevcut.OynandiMi = mac.OynandiMi;

            if (mac.OynandiMi == 1)
            {
                mevcut.EvSahibiSkor = mac.EvSahibiSkor;
                mevcut.DeplasmanSkor = mac.DeplasmanSkor;
            }
            else
            {
                mevcut.EvSahibiSkor = null;
                mevcut.DeplasmanSkor = null;
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Maç bilgileri ve skor güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        await PopulateDropdownsAsync(mac.TurnuvaId, mac.EvSahibiTakimId, mac.DeplasmanTakimId);
        return View(mac);
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var mac = await _context.Maclar.FindAsync(id);
        if (mac != null)
        {
            mac.Durum = 0; // Soft Delete
            await _context.SaveChangesAsync();
            TempData["Success"] = "Maç silindi (pasife alındı).";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateDropdownsAsync(int? turnuvaId = null, int? evId = null, int? depId = null)
    {
        ViewBag.Turnuvalar = new SelectList(
            await _context.Turnuvalar.Where(t => t.Durum == 1).ToListAsync(),
            "TurnuvaId", "TurnuvaAdi", turnuvaId);

        var takimlar = await _context.Takimlar.Where(t => t.Durum == 1).OrderBy(t => t.TakimAdi).ToListAsync();
        ViewBag.EvSahibiTakimlar = new SelectList(takimlar, "TakimId", "TakimAdi", evId);
        ViewBag.DeplasmanTakimlar = new SelectList(takimlar, "TakimId", "TakimAdi", depId);
    }
}
