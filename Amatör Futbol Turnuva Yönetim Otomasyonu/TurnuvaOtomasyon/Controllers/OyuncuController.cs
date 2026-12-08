using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TurnuvaOtomasyon.Models;
using TurnuvaOtomasyon.Services;

namespace TurnuvaOtomasyon.Controllers;

public class OyuncuController : Controller
{
    private readonly TurnuvaContext _context;
    private readonly IWebHostEnvironment _env;
    private readonly AiAnalizService _aiService;

    private static readonly string[] Mevkiler = new[]
    {
        "Kaleci (KL)",
        "Sağ Bek (SĞB)",
        "Sol Bek (SLB)",
        "Stoper (STP)",
        "Ön Libero (MDO)",
        "Merkez Orta Saha (MO)",
        "Ofansif Orta Saha (MOO)",
        "Sağ Kanat (SĞK)",
        "Sol Kanat (SLK)",
        "Santrafor (SNT)"
    };

    public OyuncuController(TurnuvaContext context, IWebHostEnvironment env, AiAnalizService aiService)
    {
        _context = context;
        _env = env;
        _aiService = aiService;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Index(string? ad, string? mevki, int? takimId, int page = 1)
    {
        const int pageSize = 6;
        if (page < 1) page = 1;

        var query = _context.Oyuncular
            .Include(o => o.Takim)
            .Where(o => o.Durum >= 0 && o.Takim != null && o.Takim.Durum == 1)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(ad))
        {
            var term = ad.Trim().ToLower();
            query = query.Where(o => o.Ad.ToLower().Contains(term) || o.Soyad.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(mevki))
        {
            query = query.Where(o => o.Mevki == mevki);
        }

        if (takimId.HasValue && takimId.Value > 0)
        {
            query = query.Where(o => o.TakimId == takimId.Value);
        }

        var totalCount = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        if (totalPages < 1) totalPages = 1;
        if (page > totalPages) page = totalPages;

        var oyuncular = await query
            .OrderByDescending(o => o.GolSayisi)
            .ThenBy(o => o.Ad)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        ViewData["AdFilter"] = ad;
        ViewData["MevkiFilter"] = mevki;
        ViewData["TakimIdFilter"] = takimId;
        ViewData["CurrentPage"] = page;
        ViewData["TotalPages"] = totalPages;
        ViewData["TotalCount"] = totalCount;

        ViewBag.Takimlar = new SelectList(
            await _context.Takimlar.Where(t => t.Durum == 1).OrderBy(t => t.TakimAdi).ToListAsync(),
            "TakimId", "TakimAdi", takimId);
        ViewBag.Mevkiler = new SelectList(Mevkiler, mevki);

        return View(oyuncular);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var oyuncu = await _context.Oyuncular
            .Include(o => o.Takim)
                .ThenInclude(t => t!.Turnuva)
            .Include(o => o.MacPerformanslar.Where(p => p.Durum == 1))
                .ThenInclude(p => p.Mac)
                    .ThenInclude(m => m!.EvSahibiTakim)
            .Include(o => o.MacPerformanslar.Where(p => p.Durum == 1))
                .ThenInclude(p => p.Mac)
                    .ThenInclude(m => m!.DeplasmanTakim)
            .FirstOrDefaultAsync(o => o.OyuncuId == id && o.Durum >= 0);

        if (oyuncu == null) return NotFound();

        var performansGecmisi = oyuncu.MacPerformanslar
            .Where(p => p.Durum == 1 && p.Mac != null && p.Mac.Durum == 1)
            .OrderBy(p => p.Mac!.MacTarihi)
            .ToList();

        ViewBag.PerformansGecmisi = performansGecmisi;
        ViewBag.MacSayisi = performansGecmisi.Count;
        ViewBag.ToplamGol = performansGecmisi.Any() ? performansGecmisi.Sum(p => p.Gol) : oyuncu.GolSayisi;
        ViewBag.ToplamAsist = performansGecmisi.Any() ? performansGecmisi.Sum(p => p.Asist) : oyuncu.AsistSayisi;
        ViewBag.OrtalamaReyting = performansGecmisi.Any() ? Math.Round(performansGecmisi.Average(p => p.Reyting), 2) : 0.0;
        ViewBag.ToplamSariKart = performansGecmisi.Sum(p => p.SariKart);
        ViewBag.ToplamKirmiziKart = performansGecmisi.Sum(p => p.KirmiziKart);
        ViewBag.AiScout = await _aiService.ScoutRaporuOlusturAsync(id);

        return View(oyuncu);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Karsilastir(int? oyuncu1Id, int? oyuncu2Id)
    {
        var tumOyuncular = await _context.Oyuncular
            .Include(o => o.Takim)
            .Where(o => o.Durum >= 0 && o.Takim != null && o.Takim.Durum == 1)
            .OrderBy(o => o.Ad)
            .ThenBy(o => o.Soyad)
            .ToListAsync();

        var selectItems = tumOyuncular.Select(o => new
        {
            o.OyuncuId,
            Display = $"{o.Ad} {o.Soyad} ({o.Takim?.TakimAdi} - {o.Mevki})"
        }).ToList();

        // Varsayılan olarak ilk iki yüksek profilli oyuncuyu seç
        if (!oyuncu1Id.HasValue && !oyuncu2Id.HasValue && tumOyuncular.Count >= 2)
        {
            var top2 = tumOyuncular.OrderByDescending(o => o.GolSayisi).Take(2).ToList();
            oyuncu1Id = top2[0].OyuncuId;
            oyuncu2Id = top2[1].OyuncuId;
        }

        ViewBag.Oyuncu1List = new SelectList(selectItems, "OyuncuId", "Display", oyuncu1Id);
        ViewBag.Oyuncu2List = new SelectList(selectItems, "OyuncuId", "Display", oyuncu2Id);

        if (oyuncu1Id.HasValue && oyuncu2Id.HasValue)
        {
            var o1 = await LoadOyuncuWithPerformansAsync(oyuncu1Id.Value);
            var o2 = await LoadOyuncuWithPerformansAsync(oyuncu2Id.Value);

            if (o1 != null && o2 != null)
            {
                ViewBag.Oyuncu1 = o1;
                ViewBag.Oyuncu2 = o2;

                var p1 = o1.MacPerformanslar.Where(p => p.Durum == 1 && p.Mac != null && p.Mac.Durum == 1).ToList();
                var p2 = o2.MacPerformanslar.Where(p => p.Durum == 1 && p.Mac != null && p.Mac.Durum == 1).ToList();

                ViewBag.O1_Mac = p1.Count;
                ViewBag.O1_Gol = p1.Any() ? p1.Sum(x => x.Gol) : o1.GolSayisi;
                ViewBag.O1_Asist = p1.Any() ? p1.Sum(x => x.Asist) : o1.AsistSayisi;
                ViewBag.O1_Reyting = p1.Any() ? Math.Round(p1.Average(x => x.Reyting), 2) : 0.0;
                ViewBag.O1_Sari = p1.Sum(x => x.SariKart);
                ViewBag.O1_Kirmizi = p1.Sum(x => x.KirmiziKart);

                ViewBag.O2_Mac = p2.Count;
                ViewBag.O2_Gol = p2.Any() ? p2.Sum(x => x.Gol) : o2.GolSayisi;
                ViewBag.O2_Asist = p2.Any() ? p2.Sum(x => x.Asist) : o2.AsistSayisi;
                ViewBag.O2_Reyting = p2.Any() ? Math.Round(p2.Average(x => x.Reyting), 2) : 0.0;
                ViewBag.O2_Sari = p2.Sum(x => x.SariKart);
                ViewBag.O2_Kirmizi = p2.Sum(x => x.KirmiziKart);

                ViewBag.AiKarar = await _aiService.KarsilastirmaAnaliziOlusturAsync(o1.OyuncuId, o2.OyuncuId);
            }
        }

        return View();
    }

    private async Task<Oyuncu?> LoadOyuncuWithPerformansAsync(int id)
    {
        return await _context.Oyuncular
            .Include(o => o.Takim)
            .Include(o => o.MacPerformanslar.Where(p => p.Durum == 1))
                .ThenInclude(p => p.Mac)
            .FirstOrDefaultAsync(o => o.OyuncuId == id && o.Durum >= 0);
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await PopulateDropdownsAsync();
        return View(new Oyuncu { Durum = 1, Yas = 22, FormaNo = 10 });
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Oyuncu oyuncu, IFormFile? resimFile)
    {
        if (ModelState.IsValid)
        {
            if (resimFile != null && resimFile.Length > 0)
            {
                oyuncu.ResimYolu = await SavePlayerImageAsync(resimFile);
            }

            _context.Oyuncular.Add(oyuncu);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Oyuncu başarıyla eklendi.";
            return RedirectToAction(nameof(Index));
        }

        await PopulateDropdownsAsync(oyuncu.TakimId, oyuncu.Mevki);
        return View(oyuncu);
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var oyuncu = await _context.Oyuncular.FirstOrDefaultAsync(o => o.OyuncuId == id && o.Durum >= 0);
        if (oyuncu == null) return NotFound();

        await PopulateDropdownsAsync(oyuncu.TakimId, oyuncu.Mevki);
        return View(oyuncu);
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Oyuncu oyuncu, IFormFile? resimFile)
    {
        if (id != oyuncu.OyuncuId) return NotFound();

        if (ModelState.IsValid)
        {
            var mevcut = await _context.Oyuncular.FindAsync(id);
            if (mevcut == null || mevcut.Durum < 0) return NotFound();

            mevcut.Ad = oyuncu.Ad;
            mevcut.Soyad = oyuncu.Soyad;
            mevcut.FormaNo = oyuncu.FormaNo;
            mevcut.Mevki = oyuncu.Mevki;
            mevcut.Yas = oyuncu.Yas;
            mevcut.GolSayisi = oyuncu.GolSayisi;
            mevcut.AsistSayisi = oyuncu.AsistSayisi;
            mevcut.TakimId = oyuncu.TakimId;
            mevcut.Durum = oyuncu.Durum;

            if (resimFile != null && resimFile.Length > 0)
            {
                mevcut.ResimYolu = await SavePlayerImageAsync(resimFile);
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Oyuncu bilgileri güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        await PopulateDropdownsAsync(oyuncu.TakimId, oyuncu.Mevki);
        return View(oyuncu);
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var oyuncu = await _context.Oyuncular.FindAsync(id);
        if (oyuncu != null)
        {
            oyuncu.Durum = -1;
            await _context.SaveChangesAsync();
            TempData["Success"] = "Oyuncu silindi.";
        }
        return RedirectToAction(nameof(Index));
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpPost]
    public async Task<JsonResult> DurumDegistir(int id)
    {
        var oyuncu = await _context.Oyuncular.FindAsync(id);
        if (oyuncu == null || oyuncu.Durum < 0)
        {
            return Json(new { success = false, message = "Oyuncu bulunamadı." });
        }

        oyuncu.Durum = oyuncu.Durum == 1 ? 0 : 1;
        await _context.SaveChangesAsync();

        return Json(new
        {
            success = true,
            durum = oyuncu.Durum,
            durumText = oyuncu.Durum == 1 ? "Kadroda" : "Cezalı / Sakat"
        });
    }

    private async Task PopulateDropdownsAsync(int? selectedTakimId = null, string? selectedMevki = null)
    {
        ViewBag.Takimlar = new SelectList(
            await _context.Takimlar.Where(t => t.Durum == 1).OrderBy(t => t.TakimAdi).ToListAsync(),
            "TakimId", "TakimAdi", selectedTakimId);
        ViewBag.Mevkiler = new SelectList(Mevkiler, selectedMevki);
    }

    private async Task<string> SavePlayerImageAsync(IFormFile file)
    {
        var folder = Path.Combine(_env.WebRootPath, "PlayerImages");
        if (!Directory.Exists(folder))
            Directory.CreateDirectory(folder);

        var ext = Path.GetExtension(file.FileName);
        var fileName = $"{Guid.NewGuid()}{ext}";
        var fullPath = Path.Combine(folder, fileName);

        using (var stream = new FileStream(fullPath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        return $"/PlayerImages/{fileName}";
    }
}
