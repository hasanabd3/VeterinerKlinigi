using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;

namespace VeterinerKlinigi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class KullanicilarController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly ApplicationDbContext _context;

        public KullanicilarController(
            UserManager<IdentityUser> userManager,
            ApplicationDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var kullanicilar = await _userManager.Users
                .OrderBy(u => u.Email)
                .ToListAsync();

            var roller = new Dictionary<string, string>();

            foreach (var kullanici in kullanicilar)
            {
                var kullaniciRolleri = await _userManager
                    .GetRolesAsync(kullanici);

                roller[kullanici.Id] =
                    string.Join(", ", kullaniciRolleri);
            }

            ViewBag.Roller = roller;

            return View(kullanicilar);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RolDegistir(
            string id, string rol)
        {
            if (rol != "Üye" && rol != "Veteriner")
                return BadRequest();

            var kullanici = await _userManager.FindByIdAsync(id);

            if (kullanici == null)
                return NotFound();

            if (await _userManager.IsInRoleAsync(kullanici, "Admin"))
                return Forbid();

            if (rol == "Üye" &&
                await _context.Veterinerler
                    .AnyAsync(v => v.KullaniciId == id))
            {
                TempData["Hata"] =
                    "Veteriner hesabının bağlantısı kaldırılmalıdır.";

                return RedirectToAction(nameof(Index));
            }

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            var mevcutRoller =
                await _userManager.GetRolesAsync(kullanici);

            if (mevcutRoller.Count > 0)
            {
                var silmeSonucu = await _userManager
                    .RemoveFromRolesAsync(kullanici, mevcutRoller);

                if (!silmeSonucu.Succeeded)
                {
                    await transaction.RollbackAsync();
                    TempData["Hata"] = "Roller güncellenemedi.";
                    return RedirectToAction(nameof(Index));
                }
            }

            var sonuc = await _userManager
                .AddToRoleAsync(kullanici, rol);

            if (!sonuc.Succeeded)
            {
                await transaction.RollbackAsync();
                TempData["Hata"] = "Rol değiştirilemedi.";
                return RedirectToAction(nameof(Index));
            }

            var damgaSonucu = await _userManager
                .UpdateSecurityStampAsync(kullanici);

            if (!damgaSonucu.Succeeded)
            {
                await transaction.RollbackAsync();
                TempData["Hata"] = "Hesap güncellenemedi.";
                return RedirectToAction(nameof(Index));
            }

            await transaction.CommitAsync();

            TempData["Basari"] =
                "Kullanıcı rolü başarıyla güncellendi.";

            return RedirectToAction(nameof(Index));
        }
    }
}