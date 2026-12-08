using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TurnuvaOtomasyon.Models;

namespace TurnuvaOtomasyon.Controllers;

[Authorize(Policy = "AdminOnly")]
public class UserController : Controller
{
    private readonly TurnuvaContext _context;

    public UserController(TurnuvaContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var users = await _context.Users
            .OrderBy(u => u.UserId)
            .ToListAsync();
        return View(users);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new User { Role = "User", Durum = 1 });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(User user)
    {
        if (await _context.Users.AnyAsync(u => u.UserName.ToLower() == user.UserName.Trim().ToLower()))
        {
            ModelState.AddModelError("UserName", "Bu kullanıcı adı zaten kayıtlı.");
        }

        if (ModelState.IsValid)
        {
            user.UserName = user.UserName.Trim();
            user.Durum = 1;
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Kullanıcı ({user.UserName}) başarıyla oluşturuldu.";
            return RedirectToAction(nameof(Index));
        }

        return View(user);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return NotFound();
        return View(user);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, User user)
    {
        if (id != user.UserId) return NotFound();

        if (await _context.Users.AnyAsync(u => u.UserId != id && u.UserName.ToLower() == user.UserName.Trim().ToLower()))
        {
            ModelState.AddModelError("UserName", "Bu kullanıcı adı başka bir kullanıcı tarafından kullanılıyor.");
        }

        if (ModelState.IsValid)
        {
            var mevcut = await _context.Users.FindAsync(id);
            if (mevcut == null) return NotFound();

            mevcut.UserName = user.UserName.Trim();
            mevcut.Password = user.Password;
            mevcut.Role = user.Role;
            mevcut.Durum = user.Durum;

            await _context.SaveChangesAsync();
            TempData["Success"] = "Kullanıcı bilgileri güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        return View(user);
    }

    [HttpPost]
    public async Task<JsonResult> DurumDegistir(int id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null)
        {
            return Json(new { success = false, message = "Kullanıcı bulunamadı." });
        }

        if (user.UserName.Equals(User.Identity?.Name, StringComparison.OrdinalIgnoreCase) && user.Durum == 1)
        {
            return Json(new { success = false, message = "Aktif oturum açtığınız kendi hesabınızı pasife alamazsınız." });
        }

        user.Durum = user.Durum == 1 ? 0 : 1;
        await _context.SaveChangesAsync();

        return Json(new
        {
            success = true,
            durum = user.Durum,
            durumText = user.Durum == 1 ? "Aktif" : "Pasif"
        });
    }
}
