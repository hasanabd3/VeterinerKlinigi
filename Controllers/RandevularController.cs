using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Services;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers
{
    [Authorize(Roles = "Admin,Veteriner,Üye")]
    public class RandevularController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly RandevuService _randevuService;

        public RandevularController(
            ApplicationDbContext context,
            RandevuService randevuService)
        {
            _context = context;
            _randevuService = randevuService;
        }

        // Randevuları listeleme
        public async Task<IActionResult> Index()
        {
            var kullaniciId =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (kullaniciId == null)
                return Forbid();

            var sorgu = _context.Randevular
                .Include(r => r.EvcilHayvan)
                .Include(r => r.Veteriner)
                .Include(r => r.Hizmet)
                .AsQueryable();

            if (User.IsInRole("Admin"))
            {
                // Admin tüm randevuları görebilir.
            }
            else if (User.IsInRole("Veteriner"))
            {
                sorgu = sorgu.Where(r =>
                    r.Veteriner.KullaniciId == kullaniciId);
            }
            else
            {
                sorgu = sorgu.Where(r =>
                    r.EvcilHayvan.SahipId == kullaniciId);
            }

            var randevular = await sorgu
                .OrderByDescending(r => r.TarihSaat)
                .ToListAsync();

            return View(randevular);
        }

        // Randevu oluşturma sayfası
        [HttpGet]
        [Authorize(Roles = "Üye")]
        public async Task<IActionResult> Create()
        {
            var kullaniciId =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (kullaniciId == null)
                return Forbid();

            await ListeleriYukle(kullaniciId);

            return View();
        }

        // Uygun saatleri JSON olarak getirme
        [HttpGet]
        [Authorize(Roles = "Üye")]
        public async Task<IActionResult> UygunSaatler(
            int veterinerId,
            int hizmetId,
            DateTime tarih)
        {
            var saatler = await _randevuService
                .UygunSaatleriGetirAsync(
                    veterinerId,
                    hizmetId,
                    tarih);

            return Json(saatler.Select(s => new
            {
                value = s.ToString("yyyy-MM-ddTHH:mm:ss"),
                text = s.ToString("HH:mm")
            }));
        }

        // Randevu kaydetme
        [HttpPost]
        [Authorize(Roles = "Üye")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            int evcilHayvanId,
            int veterinerId,
            int hizmetId,
            DateTime? tarihSaat)
        {
            var kullaniciId =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (kullaniciId == null)
                return Forbid();

            if (!ModelState.IsValid || tarihSaat == null)
            {
                TempData["Hata"] =
                    "Lütfen tüm randevu bilgilerini seçiniz.";

                return RedirectToAction(nameof(Create));
            }

            var sonuc = await _randevuService
                .RandevuOlusturAsync(
                    kullaniciId,
                    evcilHayvanId,
                    veterinerId,
                    hizmetId,
                    tarihSaat.Value);

            if (!sonuc.Basarili)
            {
                TempData["Hata"] = sonuc.Mesaj;

                return RedirectToAction(nameof(Create));
            }

            TempData["Basari"] = sonuc.Mesaj;

            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [Authorize(Roles = "Admin,Veteriner")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Onayla(int id)
        {
            return await DurumDegistir(
                id, RandevuDurumu.Onaylandi);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Veteriner")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reddet(int id)
        {
            return await DurumDegistir(
                id, RandevuDurumu.Reddedildi);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Veteriner")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Tamamla(int id)
        {
            return await DurumDegistir(
                id, RandevuDurumu.Tamamlandi);
        }

        private async Task<IActionResult> DurumDegistir(
            int id, RandevuDurumu yeniDurum)
        {
            var kullaniciId =
                User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (kullaniciId == null)
                return Forbid();

            var sorgu = _context.Randevular
                .Where(r => r.Id == id);

            if (!User.IsInRole("Admin"))
            {
                sorgu = sorgu.Where(r =>
                    r.Veteriner.KullaniciId == kullaniciId);
            }

            if (!await sorgu.AnyAsync())
                return NotFound();

            var simdi = DateTime.Now;

            switch (yeniDurum)
            {
                case RandevuDurumu.Onaylandi:

                    sorgu = sorgu.Where(r =>
                        r.Durum == RandevuDurumu.Bekliyor &&
                        r.TarihSaat > simdi);

                    break;

                case RandevuDurumu.Reddedildi:

                    sorgu = sorgu.Where(r =>
                        r.Durum == RandevuDurumu.Bekliyor);

                    break;

                case RandevuDurumu.Tamamlandi:

                    sorgu = sorgu.Where(r =>
                        r.Durum == RandevuDurumu.Onaylandi &&
                        r.TarihSaat.AddMinutes(r.Sure) <= simdi);

                    break;

                default:
                    return BadRequest();
            }

            int guncellenen = await sorgu.ExecuteUpdateAsync(
                setters => setters.SetProperty(
                    r => r.Durum, yeniDurum));

            if (guncellenen == 0)
            {
                TempData["Hata"] =
                    "Randevunun mevcut durumu veya tarihi bu işleme uygun değildir.";

                return RedirectToAction(nameof(Index));
            }

            TempData["Basari"] =
                "Randevu durumu başarıyla güncellendi.";

            return RedirectToAction(nameof(Index));
        }

        private async Task ListeleriYukle(string kullaniciId)
        {
            var hayvanlar = await _context.EvcilHayvanlar
                .Where(h => h.SahipId == kullaniciId)
                .ToListAsync();

            var veterinerler = await _context.Veterinerler
                .OrderBy(v => v.AdSoyad)
                .ToListAsync();

            var hizmetler = await _context.Hizmetler
                .OrderBy(h => h.Ad)
                .ToListAsync();

            ViewBag.Hayvanlar = new SelectList(
                hayvanlar, "Id", "Ad");

            ViewBag.Veterinerler = new SelectList(
                veterinerler, "Id", "AdSoyad");

            ViewBag.Hizmetler = new SelectList(
                hizmetler, "Id", "Ad");
        }
    }
}