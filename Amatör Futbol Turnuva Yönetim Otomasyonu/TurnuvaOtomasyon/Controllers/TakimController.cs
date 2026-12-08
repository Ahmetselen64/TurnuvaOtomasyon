using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TurnuvaOtomasyon.Models;

namespace TurnuvaOtomasyon.Controllers;

public class TakimController : Controller
{
    private readonly TurnuvaContext _context;
    private readonly IWebHostEnvironment _env;

    public TakimController(TurnuvaContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        var takimlar = await _context.Takimlar
            .Include(t => t.Turnuva)
            .Include(t => t.Oyuncular.Where(o => o.Durum >= 0))
            .Where(t => t.Durum == 1)
            .OrderBy(t => t.TakimAdi)
            .ToListAsync();

        return View(takimlar);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var takim = await _context.Takimlar
            .Include(t => t.Turnuva)
            .Include(t => t.Oyuncular.Where(o => o.Durum >= 0))
                .ThenInclude(o => o.MacPerformanslar.Where(p => p.Durum == 1))
                    .ThenInclude(p => p.Mac)
            .FirstOrDefaultAsync(t => t.TakimId == id && t.Durum == 1);

        if (takim == null) return NotFound();
        return View(takim);
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        ViewBag.Turnuvalar = new SelectList(
            await _context.Turnuvalar.Where(t => t.Durum == 1).ToListAsync(),
            "TurnuvaId", "TurnuvaAdi");
        return View();
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Takim takim, IFormFile? logoFile)
    {
        if (ModelState.IsValid)
        {
            if (logoFile != null && logoFile.Length > 0)
            {
                takim.LogoYolu = await SaveLogoAsync(logoFile);
            }

            takim.Durum = 1;
            _context.Takimlar.Add(takim);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Takım başarıyla eklendi.";
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Turnuvalar = new SelectList(
            await _context.Turnuvalar.Where(t => t.Durum == 1).ToListAsync(),
            "TurnuvaId", "TurnuvaAdi", takim.TurnuvaId);
        return View(takim);
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var takim = await _context.Takimlar.FirstOrDefaultAsync(t => t.TakimId == id && t.Durum == 1);
        if (takim == null) return NotFound();

        ViewBag.Turnuvalar = new SelectList(
            await _context.Turnuvalar.Where(t => t.Durum == 1).ToListAsync(),
            "TurnuvaId", "TurnuvaAdi", takim.TurnuvaId);
        return View(takim);
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Takim takim, IFormFile? logoFile)
    {
        if (id != takim.TakimId) return NotFound();

        if (ModelState.IsValid)
        {
            var mevcut = await _context.Takimlar.FindAsync(id);
            if (mevcut == null || mevcut.Durum == 0) return NotFound();

            mevcut.TakimAdi = takim.TakimAdi;
            mevcut.FormaRengi = takim.FormaRengi;
            mevcut.TurnuvaId = takim.TurnuvaId;

            if (logoFile != null && logoFile.Length > 0)
            {
                mevcut.LogoYolu = await SaveLogoAsync(logoFile);
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Takım bilgileri güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        ViewBag.Turnuvalar = new SelectList(
            await _context.Turnuvalar.Where(t => t.Durum == 1).ToListAsync(),
            "TurnuvaId", "TurnuvaAdi", takim.TurnuvaId);
        return View(takim);
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var takim = await _context.Takimlar.FindAsync(id);
        if (takim != null)
        {
            takim.Durum = 0; // Soft Delete
            await _context.SaveChangesAsync();
            TempData["Success"] = "Takım silindi (pasife alındı).";
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task<string> SaveLogoAsync(IFormFile file)
    {
        var folder = Path.Combine(_env.WebRootPath, "TeamLogos");
        if (!Directory.Exists(folder))
            Directory.CreateDirectory(folder);

        var ext = Path.GetExtension(file.FileName);
        var fileName = $"{Guid.NewGuid()}{ext}";
        var fullPath = Path.Combine(folder, fileName);

        using (var stream = new FileStream(fullPath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        return $"/TeamLogos/{fileName}";
    }
}
