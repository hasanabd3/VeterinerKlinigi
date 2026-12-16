using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers
{
    [Authorize(Roles = "Veteriner,Üye")]
    public class MuayeneNotuController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public MuayeneNotuController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Muayene notlarını listeleme
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            if (userId == null)
                return Challenge();

            var sorgu = _context.Randevular
                .Include(r => r.EvcilHayvan)
                .Include(r => r.Veteriner)
                .Include(r => r.Hizmet)
                .Where(r => r.Durum == RandevuDurumu.Tamamlandi)
                .AsNoTracking();

            if (User.IsInRole("Veteriner"))
            {
                sorgu = sorgu.Where(r =>
                    r.Veteriner.KullaniciId == userId);
            }
            else if (User.IsInRole("Üye"))
            {
                sorgu = sorgu.Where(r =>
                    r.EvcilHayvan.SahipId == userId &&
                    r.MuayeneNotu != null &&
                    r.MuayeneNotu != "");
            }
            else
            {
                return Forbid();
            }

            var randevular = await sorgu
                .OrderByDescending(r => r.TarihSaat)
                .ToListAsync();

            return View(randevular);
        }

        // Muayene notu düzenleme sayfası
        [Authorize(Roles = "Veteriner")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var userId = _userManager.GetUserId(User);

            if (userId == null)
                return Challenge();

            var randevu = await _context.Randevular
                .FirstOrDefaultAsync(r =>
                    r.Id == id &&
                    r.Veteriner.KullaniciId == userId &&
                    r.Durum == RandevuDurumu.Tamamlandi);

            if (randevu == null)
                return NotFound();

            var model = new MuayeneNotuViewModel
            {
                RandevuId = randevu.Id,
                MuayeneNotu = randevu.MuayeneNotu ?? ""
            };

            return View(model);
        }

        // Muayene notunu kaydetme
        [Authorize(Roles = "Veteriner")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            MuayeneNotuViewModel model)
        {
            var userId = _userManager.GetUserId(User);

            if (userId == null)
                return Challenge();

            var randevu = await _context.Randevular
                .FirstOrDefaultAsync(r =>
                    r.Id == model.RandevuId &&
                    r.Veteriner.KullaniciId == userId &&
                    r.Durum == RandevuDurumu.Tamamlandi);

            if (randevu == null)
                return NotFound();

            if (!ModelState.IsValid)
                return View(model);

            randevu.MuayeneNotu = model.MuayeneNotu.Trim();

            await _context.SaveChangesAsync();

            TempData["Basari"] =
                "Muayene notu başarıyla kaydedildi.";

            return RedirectToAction(nameof(Index));
        }
    }
}