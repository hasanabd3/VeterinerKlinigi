using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;

namespace VeterinerKlinigi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class VeterinerHesaplarController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public VeterinerHesaplarController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var veterinerler = await _context.Veterinerler
                .Include(v => v.Kullanici)
                .OrderBy(v => v.AdSoyad)
                .ToListAsync();

            return View(veterinerler);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var veteriner = await _context.Veterinerler
                .FindAsync(id);

            if (veteriner == null)
                return NotFound();

            await KullanicilariYukle(id, veteriner.KullaniciId);

            return View(veteriner);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, string? kullaniciId)
        {
            var veteriner = await _context.Veterinerler
                .FindAsync(id);

            if (veteriner == null)
                return NotFound();

            kullaniciId = string.IsNullOrWhiteSpace(kullaniciId)
                ? null : kullaniciId;

            if (kullaniciId != null)
            {
                var kullanici = await _userManager
                    .FindByIdAsync(kullaniciId);

                if (kullanici == null ||
                    !await _userManager.IsInRoleAsync(
                        kullanici, "Veteriner"))
                {
                    ModelState.AddModelError("",
                        "Geçerli bir veteriner hesabı seçiniz.");
                }

                bool kullaniliyor = await _context.Veterinerler
                    .AnyAsync(v =>
                        v.KullaniciId == kullaniciId &&
                        v.Id != id);

                if (kullaniliyor)
                {
                    ModelState.AddModelError("",
                        "Bu kullanıcı başka bir veterinere bağlıdır.");
                }
            }

            if (veteriner.KullaniciId != null &&
                veteriner.KullaniciId != kullaniciId)
            {
                bool randevuVarMi = await _context.Randevular
                    .AnyAsync(r => r.VeterinerId == id);

                if (randevuVarMi)
                {
                    ModelState.AddModelError("",
                        "Randevusu bulunan veterinerin hesap bağlantısı değiştirilemez.");
                }
            }

            if (!ModelState.IsValid)
            {
                await KullanicilariYukle(id, kullaniciId);
                return View(veteriner);
            }

            veteriner.KullaniciId = kullaniciId;

            await _context.SaveChangesAsync();

            TempData["Basari"] =
                "Veteriner hesap bağlantısı güncellendi.";

            return RedirectToAction(nameof(Index));
        }

        private async Task KullanicilariYukle(
            int veterinerId, string? seciliId)
        {
            var kullanicilar = await _userManager
                .GetUsersInRoleAsync("Veteriner");

            var kullanilanIdler = await _context.Veterinerler
                .Where(v =>
                    v.Id != veterinerId &&
                    v.KullaniciId != null)
                .Select(v => v.KullaniciId)
                .ToListAsync();

            var uygunKullanicilar = kullanicilar
                .Where(u => !kullanilanIdler.Contains(u.Id))
                .OrderBy(u => u.Email)
                .ToList();

            ViewBag.Kullanicilar = new SelectList(
                uygunKullanicilar,
                "Id",
                "Email",
                seciliId);
        }
    }
}