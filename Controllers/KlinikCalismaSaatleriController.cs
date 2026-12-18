using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class KlinikCalismaSaatleriController : Controller
    {
        private readonly ApplicationDbContext _context;

        public KlinikCalismaSaatleriController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        // Çalışma saatlerini listeleme
        public async Task<IActionResult> Index()
        {
            var saatler = await _context.KlinikCalismaSaatleri
                .ToListAsync();

            saatler = saatler
                .OrderBy(s => ((int)s.Gun + 6) % 7)
                .ToList();

            return View(saatler);
        }

        // Yeni çalışma saati ekleme
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Gun,AcilisSaati,KapanisSaati,AcikMi")]
            KlinikCalismaSaati saat)
        {
            await SaatleriDogrula(saat);

            if (!ModelState.IsValid)
            {
                return View(saat);
            }

            _context.KlinikCalismaSaatleri.Add(saat);
            await _context.SaveChangesAsync();

            TempData["Basari"] =
                "Çalışma saati başarıyla eklendi.";

            return RedirectToAction(nameof(Index));
        }

        // Çalışma saatini düzenleme
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var saat = await _context.KlinikCalismaSaatleri
                .FindAsync(id);

            if (saat == null)
            {
                return NotFound();
            }

            return View(saat);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,Gun,AcilisSaati,KapanisSaati,AcikMi")]
            KlinikCalismaSaati saat)
        {
            if (id != saat.Id)
            {
                return NotFound();
            }

            var mevcutSaat = await _context.KlinikCalismaSaatleri
                .FindAsync(id);

            if (mevcutSaat == null)
            {
                return NotFound();
            }

            await SaatleriDogrula(saat);

            if (!ModelState.IsValid)
            {
                return View(saat);
            }

            mevcutSaat.Gun = saat.Gun;
            mevcutSaat.AcilisSaati = saat.AcilisSaati;
            mevcutSaat.KapanisSaati = saat.KapanisSaati;
            mevcutSaat.AcikMi = saat.AcikMi;

            await _context.SaveChangesAsync();

            TempData["Basari"] =
                "Çalışma saati başarıyla güncellendi.";

            return RedirectToAction(nameof(Index));
        }

        // Çalışma saatini silme
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var saat = await _context.KlinikCalismaSaatleri
                .FindAsync(id);

            if (saat == null)
            {
                return NotFound();
            }

            return View(saat);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var saat = await _context.KlinikCalismaSaatleri
                .FindAsync(id);

            if (saat == null)
            {
                return NotFound();
            }

            _context.KlinikCalismaSaatleri.Remove(saat);
            await _context.SaveChangesAsync();

            TempData["Basari"] =
                "Çalışma saati başarıyla silindi.";

            return RedirectToAction(nameof(Index));
        }

        // Çalışma saatlerini doğrulama
        private async Task SaatleriDogrula(
            KlinikCalismaSaati saat)
        {
            if (!Enum.IsDefined(saat.Gun))
            {
                ModelState.AddModelError(
                    "Gun",
                    "Geçerli bir gün seçiniz.");
            }

            if (saat.AcikMi &&
                saat.KapanisSaati <= saat.AcilisSaati)
            {
                ModelState.AddModelError(
                    "KapanisSaati",
                    "Kapanış saati açılış saatinden sonra olmalıdır.");
            }

            bool gunVarMi = await _context.KlinikCalismaSaatleri
                .AnyAsync(s =>
                    s.Gun == saat.Gun &&
                    s.Id != saat.Id);

            if (gunVarMi)
            {
                ModelState.AddModelError(
                    "Gun",
                    "Bu gün için zaten çalışma saati tanımlanmıştır.");
            }
        }
    }
}