using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers
{
    [Authorize(Roles = "Admin,Veteriner,Üye")]
    public class AsiKaydiController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public AsiKaydiController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Aşı kayıtlarını listeleme
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var sorgu = _context.AsiKayitlari
                .Include(a => a.EvcilHayvan)
                .AsQueryable();

            if (User.IsInRole("Admin"))
            {
                // Admin tüm aşı kayıtlarını görebilir.
            }
            else if (User.IsInRole("Üye"))
            {
                sorgu = sorgu.Where(a =>
                    a.EvcilHayvan!.SahipId == userId);
            }
            else
            {
                return Forbid();
            }

            var asiKayitlari = await sorgu
                .OrderBy(a => a.SonrakiDozTarihi)
                .ToListAsync();

            return View(asiKayitlari);

        }
        // Aşı ekleme sayfasını açma
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Hayvanlar = await _context.EvcilHayvanlar
                .OrderBy(h => h.Ad)
                .ToListAsync();

            return View();
        }

        // Yeni aşı kaydını kaydetme
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("AsiAdi,AsiTarihi,SonrakiDozTarihi,EvcilHayvanId")]
    AsiKaydi asiKaydi)
        {
            if (!await _context.EvcilHayvanlar
                .AnyAsync(h => h.Id == asiKaydi.EvcilHayvanId))
            {
                ModelState.AddModelError(
                    "EvcilHayvanId",
                    "Geçerli bir hayvan seçiniz.");
            }

            if (asiKaydi.AsiTarihi > DateTime.Today)
            {
                ModelState.AddModelError(
                    "AsiTarihi",
                    "Aşı tarihi gelecekte olamaz.");
            }

            if (asiKaydi.SonrakiDozTarihi <= asiKaydi.AsiTarihi)
            {
                ModelState.AddModelError(
                    "SonrakiDozTarihi",
                    "Sonraki doz tarihi aşı tarihinden sonra olmalıdır.");
            }

            if (ModelState.IsValid)
            {
                _context.AsiKayitlari.Add(asiKaydi);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.Hayvanlar = await _context.EvcilHayvanlar
                .OrderBy(h => h.Ad)
                .ToListAsync();

            return View(asiKaydi);
        }
        // Aşı detaylarını görüntüleme
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var userId = _userManager.GetUserId(User);

            var sorgu = _context.AsiKayitlari
                .Include(a => a.EvcilHayvan)
                .AsQueryable();

            if (User.IsInRole("Admin"))
            {
                // Admin tüm aşı kayıtlarını görebilir.
            }
            else if (User.IsInRole("Üye"))
            {
                sorgu = sorgu.Where(a =>
                    a.EvcilHayvan!.SahipId == userId);
            }
            else
            {
                return Forbid();
            }

            var asiKaydi = await sorgu
                .FirstOrDefaultAsync(a => a.Id == id);

            if (asiKaydi == null)
            {
                return NotFound();
            }

            return View(asiKaydi);
        }
        // Aşı düzenleme sayfasını açma
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var asiKaydi = await _context.AsiKayitlari
                .FindAsync(id);

            if (asiKaydi == null)
            {
                return NotFound();
            }

            ViewBag.Hayvanlar = await _context.EvcilHayvanlar
                .OrderBy(h => h.Ad)
                .ToListAsync();

            return View(asiKaydi);
        }

        // Düzenlenen aşı bilgilerini kaydetme
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("AsiAdi,AsiTarihi,SonrakiDozTarihi,EvcilHayvanId")]
    AsiKaydi model)
        {
            var asiKaydi = await _context.AsiKayitlari
                .FindAsync(id);

            if (asiKaydi == null)
            {
                return NotFound();
            }

            if (!await _context.EvcilHayvanlar
                .AnyAsync(h => h.Id == model.EvcilHayvanId))
            {
                ModelState.AddModelError(
                    "EvcilHayvanId",
                    "Geçerli bir hayvan seçiniz.");
            }

            if (model.AsiTarihi > DateTime.Today)
            {
                ModelState.AddModelError(
                    "AsiTarihi",
                    "Aşı tarihi gelecekte olamaz.");
            }

            if (model.SonrakiDozTarihi <= model.AsiTarihi)
            {
                ModelState.AddModelError(
                    "SonrakiDozTarihi",
                    "Sonraki doz tarihi aşı tarihinden sonra olmalıdır.");
            }

            if (ModelState.IsValid)
            {
                asiKaydi.AsiAdi = model.AsiAdi;
                asiKaydi.AsiTarihi = model.AsiTarihi;
                asiKaydi.SonrakiDozTarihi = model.SonrakiDozTarihi;
                asiKaydi.EvcilHayvanId = model.EvcilHayvanId;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            model.Id = id;

            ViewBag.Hayvanlar = await _context.EvcilHayvanlar
                .OrderBy(h => h.Ad)
                .ToListAsync();

            return View(model);
        }
        // Aşı silme onay sayfasını açma
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var asiKaydi = await _context.AsiKayitlari
                .Include(a => a.EvcilHayvan)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (asiKaydi == null)
            {
                return NotFound();
            }

            return View(asiKaydi);
        }

        // Aşı kaydını veritabanından silme
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var asiKaydi = await _context.AsiKayitlari
                .FindAsync(id);

            if (asiKaydi == null)
            {
                return NotFound();
            }

            _context.AsiKayitlari.Remove(asiKaydi);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        // Yaklaşan aşıları görüntüleme
        [HttpGet]
        public async Task<IActionResult> YaklasanAsilar()
        {
            var userId = _userManager.GetUserId(User);

            var bugun = DateTime.Today;
            var sonTarih = bugun.AddDays(30);

            var sorgu = _context.AsiKayitlari
                .Include(a => a.EvcilHayvan)
                .Where(a => a.SonrakiDozTarihi >= bugun &&
                            a.SonrakiDozTarihi <= sonTarih);

            if (User.IsInRole("Admin"))
            {
                // Admin tüm yaklaşan aşıları görebilir.
            }
            else if (User.IsInRole("Üye"))
            {
                sorgu = sorgu.Where(a =>
                    a.EvcilHayvan!.SahipId == userId);
            }
            else
            {
                return Forbid();
            }

            var asilar = await sorgu
                .OrderBy(a => a.SonrakiDozTarihi)
                .ToListAsync();

            return View(asilar);
        }
    }
}