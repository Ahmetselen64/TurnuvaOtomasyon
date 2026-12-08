using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TurnuvaOtomasyon.Models;

namespace TurnuvaOtomasyon.ViewComponents;

public class EnIyiReytingViewComponent : ViewComponent
{
    private readonly TurnuvaContext _context;

    public EnIyiReytingViewComponent(TurnuvaContext context)
    {
        _context = context;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var oyuncular = await _context.Oyuncular
            .Include(o => o.Takim)
            .Include(o => o.MacPerformanslar.Where(p => p.Durum == 1))
                .ThenInclude(p => p.Mac)
            .Where(o => o.Durum >= 0 && o.Takim != null && o.Takim.Durum == 1)
            .ToListAsync();

        var sirali = oyuncular
            .Select(o =>
            {
                var aktif = o.MacPerformanslar.Where(p => p.Durum == 1 && p.Mac != null && p.Mac.Durum == 1).ToList();
                return new OyuncuReytingItem
                {
                    Oyuncu = o,
                    MacSayisi = aktif.Count,
                    OrtalamaReyting = aktif.Any() ? Math.Round(aktif.Average(p => p.Reyting), 2) : 0.0
                };
            })
            .Where(x => x.MacSayisi > 0)
            .OrderByDescending(x => x.OrtalamaReyting)
            .ThenByDescending(x => x.MacSayisi)
            .Take(5)
            .ToList();

        return View(sirali);
    }
}
