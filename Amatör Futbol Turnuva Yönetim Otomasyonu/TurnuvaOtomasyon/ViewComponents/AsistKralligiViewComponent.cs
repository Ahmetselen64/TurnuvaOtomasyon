using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TurnuvaOtomasyon.Models;

namespace TurnuvaOtomasyon.ViewComponents;

public class AsistKralligiViewComponent : ViewComponent
{
    private readonly TurnuvaContext _context;

    public AsistKralligiViewComponent(TurnuvaContext context)
    {
        _context = context;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var asistciler = await _context.Oyuncular
            .Include(o => o.Takim)
            .Where(o => o.Durum >= 0 && o.Takim != null && o.Takim.Durum == 1)
            .OrderByDescending(o => o.AsistSayisi)
            .ThenByDescending(o => o.GolSayisi)
            .ThenBy(o => o.Ad)
            .Take(5)
            .ToListAsync();

        return View(asistciler);
    }
}
