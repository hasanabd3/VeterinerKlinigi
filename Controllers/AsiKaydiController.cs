using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers
{
    [Authorize(Roles = "Admin,Veteriner,Üye")]
    public class AsiKaydiController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly AsiService _asiService;

        public AsiKaydiController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager,
            AsiService asiService)
        {
            _context = context;
            _userManager = userManager;
            _asiService = asiService;
        }

        private bool AdminMi => User.IsInRole("Admin");

        private bool VeterinerMi => User.IsInRole("Veteriner");

        // Yetkili hayvanları seçim listesine yükleme
        private async Task HayvanlariYukleAsync(
            string userId,
            int? mevcutHayvanId = null)
        {
            var hayvanlar = await _asiService
                .YetkiliHayvanlariGetirAsync(
                    userId,
                    AdminMi,
                    VeterinerMi);

            if (!AdminMi && mevcutHayvanId.HasValue)
            {
                hayvanlar = hayvanlar
                    .Where(h => h.Id == mevcutHayvanId.Value)
                    .ToList();
            }

            ViewBag.Hayvanlar = hayvanlar;
        }

        // Aşı tarihi doğrulaması
        private void AsiTarihleriniDogrula(AsiKaydi asi)
        {
            if (asi.AsiTarihi > DateTime.Today)
            {
                ModelState.AddModelError(
                    "AsiTarihi",
                    "Aşı tarihi gelecekte olamaz.");
            }

            if (asi.SonrakiDozTarihi <= asi.AsiTarihi)
            {
                ModelState.AddModelError(
                    "SonrakiDozTarihi",
                    "Sonraki doz tarihi aşı tarihinden sonra olmalıdır.");
            }
        }

        // Aşı kayıtlarını listeleme
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
            {
                return Forbid();
            }

            var asiKayitlari = await _asiService
                .AsilariGetirAsync(
                    userId,
                    AdminMi,
                    VeterinerMi);

            return View(asiKayitlari);
        }

        // Aşı ekleme sayfasını açma
        [Authorize(Roles = "Admin,Veteriner")]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
            {
                return Forbid();
            }

            await HayvanlariYukleAsync(userId);

            return View();
        }

        // Yeni aşı kaydını kaydetme
        [Authorize(Roles = "Admin,Veteriner")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("AsiAdi,AsiTarihi,SonrakiDozTarihi,EvcilHayvanId")]
            AsiKaydi asiKaydi)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
            {
                return Forbid();
            }

            bool yetkiliMi = await _asiService
                .HayvanaErisimVarMiAsync(
                    asiKaydi.EvcilHayvanId,
                    userId,
                    AdminMi,
                    VeterinerMi);

            if (!yetkiliMi)
            {
                ModelState.AddModelError(
                    "EvcilHayvanId",
                    "Geçerli ve yetkili olduğunuz bir hayvan seçiniz.");
            }

            AsiTarihleriniDogrula(asiKaydi);

            if (ModelState.IsValid)
            {
                _context.AsiKayitlari.Add(asiKaydi);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            await HayvanlariYukleAsync(userId);

            return View(asiKaydi);
        }

        // Aşı detaylarını görüntüleme
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
            {
                return Forbid();
            }

            var asiKaydi = await _asiService
                .AsiDetayGetirAsync(
                    id,
                    userId,
                    AdminMi,
                    VeterinerMi);

            if (asiKaydi == null)
            {
                return NotFound();
            }

            return View(asiKaydi);
        }

        // Aşı düzenleme sayfasını açma
        [Authorize(Roles = "Admin,Veteriner")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
            {
                return Forbid();
            }

            var asiKaydi = await _asiService
                .AsiDetayGetirAsync(
                    id,
                    userId,
                    AdminMi,
                    VeterinerMi);

            if (asiKaydi == null)
            {
                return NotFound();
            }

            await HayvanlariYukleAsync(
                userId,
                asiKaydi.EvcilHayvanId);

            return View(asiKaydi);
        }

        // Düzenlenen aşı bilgilerini kaydetme
        [Authorize(Roles = "Admin,Veteriner")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("AsiAdi,AsiTarihi,SonrakiDozTarihi,EvcilHayvanId")]
            AsiKaydi model)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
            {
                return Forbid();
            }

            var asiKaydi = await _context.AsiKayitlari
                .FindAsync(id);

            if (asiKaydi == null)
            {
                return NotFound();
            }

            // Mevcut kayıt için erişim kontrolü
            bool mevcutKaydaYetkiliMi = await _asiService
                .HayvanaErisimVarMiAsync(
                    asiKaydi.EvcilHayvanId,
                    userId,
                    AdminMi,
                    VeterinerMi);

            if (!mevcutKaydaYetkiliMi)
            {
                return NotFound();
            }

            // Veteriner aşı kaydını başka hayvana aktaramaz
            if (!AdminMi &&
                model.EvcilHayvanId != asiKaydi.EvcilHayvanId)
            {
                ModelState.AddModelError(
                    "EvcilHayvanId",
                    "Aşı kaydının ait olduğu hayvan değiştirilemez.");
            }

            // Gönderilen hayvan için erişim kontrolü
            bool hayvanaYetkiliMi = await _asiService
                .HayvanaErisimVarMiAsync(
                    model.EvcilHayvanId,
                    userId,
                    AdminMi,
                    VeterinerMi);

            if (!hayvanaYetkiliMi)
            {
                ModelState.AddModelError(
                    "EvcilHayvanId",
                    "Geçerli ve yetkili olduğunuz bir hayvan seçiniz.");
            }

            AsiTarihleriniDogrula(model);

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

            await HayvanlariYukleAsync(
                userId,
                asiKaydi.EvcilHayvanId);

            return View(model);
        }

        // Aşı silme sayfasını açma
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

        // Aşı kaydını silme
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

            if (string.IsNullOrEmpty(userId))
            {
                return Forbid();
            }

            var asilar = await _asiService
                .YaklasanAsilariGetirAsync(
                    userId,
                    AdminMi,
                    VeterinerMi);

            return View(asilar);
        }
    }
}