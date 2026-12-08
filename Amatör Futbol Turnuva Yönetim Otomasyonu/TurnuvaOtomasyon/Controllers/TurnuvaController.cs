using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TurnuvaOtomasyon.Models;

namespace TurnuvaOtomasyon.Controllers;

public class TurnuvaController : Controller
{
    private readonly TurnuvaContext _context;

    public TurnuvaController(TurnuvaContext context)
    {
        _context = context;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        var turnuvalar = await _context.Turnuvalar
            .Include(t => t.Takimlar.Where(tk => tk.Durum == 1))
            .Include(t => t.Maclar.Where(m => m.Durum == 1))
            .Where(t => t.Durum == 1)
            .OrderByDescending(t => t.BaslangicTarihi)
            .ToListAsync();

        return View(turnuvalar);
    }

    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var turnuva = await _context.Turnuvalar
            .Include(t => t.Takimlar.Where(tk => tk.Durum == 1))
            .Include(t => t.Maclar.Where(m => m.Durum == 1))
                .ThenInclude(m => m.EvSahibiTakim)
            .Include(t => t.Maclar.Where(m => m.Durum == 1))
                .ThenInclude(m => m.DeplasmanTakim)
            .FirstOrDefaultAsync(t => t.TurnuvaId == id && t.Durum == 1);

        if (turnuva == null) return NotFound();
        return View(turnuva);
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpGet]
    public IActionResult Create()
    {
        return View(new Turnuva { BaslangicTarihi = DateTime.Today });
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Turnuva turnuva)
    {
        if (ModelState.IsValid)
        {
            turnuva.Durum = 1;
            _context.Turnuvalar.Add(turnuva);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Turnuva başarıyla eklendi.";
            return RedirectToAction(nameof(Index));
        }
        return View(turnuva);
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var turnuva = await _context.Turnuvalar.FirstOrDefaultAsync(t => t.TurnuvaId == id && t.Durum == 1);
        if (turnuva == null) return NotFound();
        return View(turnuva);
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Turnuva turnuva)
    {
        if (id != turnuva.TurnuvaId) return NotFound();

        if (ModelState.IsValid)
        {
            var mevcut = await _context.Turnuvalar.FindAsync(id);
            if (mevcut == null || mevcut.Durum == 0) return NotFound();

            mevcut.TurnuvaAdi = turnuva.TurnuvaAdi;
            mevcut.Sezon = turnuva.Sezon;
            mevcut.BaslangicTarihi = turnuva.BaslangicTarihi;

            await _context.SaveChangesAsync();
            TempData["Success"] = "Turnuva bilgileri güncellendi.";
            return RedirectToAction(nameof(Index));
        }
        return View(turnuva);
    }

    [Authorize(Policy = "AdminOnly")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var turnuva = await _context.Turnuvalar.FindAsync(id);
        if (turnuva != null)
        {
            turnuva.Durum = 0; // Soft Delete
            await _context.SaveChangesAsync();
            TempData["Success"] = "Turnuva silindi (pasife alındı).";
        }
        return RedirectToAction(nameof(Index));
    }
}
