using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TurnuvaOtomasyon.Models;

namespace TurnuvaOtomasyon.ViewComponents;

public class PuanDurumuViewComponent : ViewComponent
{
    private readonly TurnuvaContext _context;

    public PuanDurumuViewComponent(TurnuvaContext context)
    {
        _context = context;
    }

    public async Task<IViewComponentResult> InvokeAsync(int? turnuvaId = null)
    {
        var takimlarQuery = _context.Takimlar.Where(t => t.Durum == 1).AsQueryable();
        var maclarQuery = _context.Maclar
            .Where(m => m.Durum == 1 && m.OynandiMi == 1)
            .OrderBy(m => m.MacTarihi)
            .AsQueryable();

        if (turnuvaId.HasValue)
        {
            takimlarQuery = takimlarQuery.Where(t => t.TurnuvaId == turnuvaId.Value);
            maclarQuery = maclarQuery.Where(m => m.TurnuvaId == turnuvaId.Value);
        }

        var takimlar = await takimlarQuery.ToListAsync();
        var maclar = await maclarQuery.ToListAsync();

        var tablo = takimlar.ToDictionary(
            t => t.TakimId,
            t => new PuanDurumuItem
            {
                TakimId = t.TakimId,
                TakimAdi = t.TakimAdi,
                LogoYolu = t.LogoYolu,
                FormaRengi = t.FormaRengi
            });

        foreach (var mac in maclar)
        {
            if (!mac.EvSahibiSkor.HasValue || !mac.DeplasmanSkor.HasValue)
                continue;

            int evSkor = mac.EvSahibiSkor.Value;
            int depSkor = mac.DeplasmanSkor.Value;

            if (tablo.TryGetValue(mac.EvSahibiTakimId, out var ev))
            {
                ev.Oynanan++;
                ev.AtilanGol += evSkor;
                ev.YenilenGol += depSkor;
                if (evSkor > depSkor) { ev.Galibiyet++; ev.SonBesMac.Add("G"); }
                else if (evSkor == depSkor) { ev.Beraberlik++; ev.SonBesMac.Add("B"); }
                else { ev.Maglubiyet++; ev.SonBesMac.Add("M"); }
            }

            if (tablo.TryGetValue(mac.DeplasmanTakimId, out var dep))
            {
                dep.Oynanan++;
                dep.AtilanGol += depSkor;
                dep.YenilenGol += evSkor;
                if (depSkor > evSkor) { dep.Galibiyet++; dep.SonBesMac.Add("G"); }
                else if (depSkor == evSkor) { dep.Beraberlik++; dep.SonBesMac.Add("B"); }
                else { dep.Maglubiyet++; dep.SonBesMac.Add("M"); }
            }
        }

        // Son 5 maçı tut
        foreach (var item in tablo.Values)
        {
            if (item.SonBesMac.Count > 5)
            {
                item.SonBesMac = item.SonBesMac.TakeLast(5).ToList();
            }
        }

        var sirali = tablo.Values
            .OrderByDescending(x => x.Puan)
            .ThenByDescending(x => x.Averaj)
            .ThenByDescending(x => x.AtilanGol)
            .ThenBy(x => x.TakimAdi)
            .ToList();

        return View(sirali);
    }
}
