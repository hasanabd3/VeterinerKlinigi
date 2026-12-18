using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class MusaitliklerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MusaitliklerController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var musaitlikler = await _context.Musaitlikler
                .Include(m => m.Veteriner)
                .OrderBy(m => m.Veteriner.AdSoyad)
                .ThenBy(m => ((int)m.Gun + 6) % 7)
                .ThenBy(m => m.BaslangicSaati)
                .ToListAsync();

            return View(musaitlikler);
        }

        public async Task<IActionResult> Create()
        {
            await VeterinerleriYukle();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("VeterinerId,Gun,BaslangicSaati,BitisSaati")]
            Musaitlik musaitlik)
        {
            ModelState.Remove("Veteriner");

            if (!Enum.IsDefined(musaitlik.Gun))
            {
                ModelState.AddModelError("Gun",
                    "Geçerli bir gün seçiniz.");
            }

            if (musaitlik.BitisSaati <= musaitlik.BaslangicSaati)
            {
                ModelState.AddModelError("BitisSaati",
                    "Bitiş saati başlangıç saatinden sonra olmalıdır.");
            }

            var veterinerVarMi = await _context.Veterinerler
                .AnyAsync(v => v.Id == musaitlik.VeterinerId);

            if (!veterinerVarMi)
            {
                ModelState.AddModelError("VeterinerId",
                    "Geçerli bir veteriner seçiniz.");
            }

            var klinikSaati = await _context.KlinikCalismaSaatleri
                .FirstOrDefaultAsync(k => k.Gun == musaitlik.Gun);

            if (klinikSaati == null || !klinikSaati.AcikMi)
            {
                ModelState.AddModelError("Gun",
                    "Klinik seçilen gün kapalıdır veya çalışma saati tanımlanmamıştır.");
            }
            else if (
                musaitlik.BaslangicSaati < klinikSaati.AcilisSaati ||
                musaitlik.BitisSaati > klinikSaati.KapanisSaati)
            {
                ModelState.AddModelError("",
                    "Müsaitlik saatleri klinik çalışma saatleri içinde olmalıdır.");
            }

            var cakismaVarMi = await _context.Musaitlikler
                .AnyAsync(m =>
                    m.VeterinerId == musaitlik.VeterinerId &&
                    m.Gun == musaitlik.Gun &&
                    m.BaslangicSaati < musaitlik.BitisSaati &&
                    m.BitisSaati > musaitlik.BaslangicSaati);

            if (cakismaVarMi)
            {
                ModelState.AddModelError("",
                    "Bu saat aralığında veterinerin başka bir müsaitlik kaydı bulunmaktadır.");
            }

            if (ModelState.IsValid)
            {
                _context.Musaitlikler.Add(musaitlik);
                await _context.SaveChangesAsync();

                TempData["Basari"] =
                    "Veteriner müsaitliği başarıyla eklendi.";

                return RedirectToAction(nameof(Index));
            }

            await VeterinerleriYukle(musaitlik.VeterinerId);
            return View(musaitlik);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var musaitlik = await _context.Musaitlikler.FindAsync(id);

            if (musaitlik == null)
                return NotFound();

            await VeterinerleriYukle(musaitlik.VeterinerId);

            return View(musaitlik);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,VeterinerId,Gun,BaslangicSaati,BitisSaati")]
    Musaitlik musaitlik)
        {
            if (id != musaitlik.Id)
                return NotFound();

            var mevcut = await _context.Musaitlikler.FindAsync(id);

            if (mevcut == null)
                return NotFound();

            ModelState.Remove("Veteriner");

            if (!Enum.IsDefined(musaitlik.Gun))
            {
                ModelState.AddModelError("Gun",
                    "Geçerli bir gün seçiniz.");
            }

            if (musaitlik.BitisSaati <= musaitlik.BaslangicSaati)
            {
                ModelState.AddModelError("BitisSaati",
                    "Bitiş saati başlangıç saatinden sonra olmalıdır.");
            }

            if (!await _context.Veterinerler
                .AnyAsync(v => v.Id == musaitlik.VeterinerId))
            {
                ModelState.AddModelError("VeterinerId",
                    "Geçerli bir veteriner seçiniz.");
            }

            var klinikSaati = await _context.KlinikCalismaSaatleri
                .FirstOrDefaultAsync(k => k.Gun == musaitlik.Gun);

            if (klinikSaati == null || !klinikSaati.AcikMi)
            {
                ModelState.AddModelError("Gun",
                    "Klinik seçilen gün kapalıdır.");
            }
            else if (
                musaitlik.BaslangicSaati < klinikSaati.AcilisSaati ||
                musaitlik.BitisSaati > klinikSaati.KapanisSaati)
            {
                ModelState.AddModelError("",
                    "Müsaitlik saatleri klinik çalışma saatleri içinde olmalıdır.");
            }

            bool cakismaVarMi = await _context.Musaitlikler
                .AnyAsync(m =>
                    m.Id != musaitlik.Id &&
                    m.VeterinerId == musaitlik.VeterinerId &&
                    m.Gun == musaitlik.Gun &&
                    m.BaslangicSaati < musaitlik.BitisSaati &&
                    m.BitisSaati > musaitlik.BaslangicSaati);

            if (cakismaVarMi)
            {
                ModelState.AddModelError("",
                    "Bu saat aralığında başka bir müsaitlik kaydı bulunmaktadır.");
            }

            if (!ModelState.IsValid)
            {
                await VeterinerleriYukle(musaitlik.VeterinerId);
                return View(musaitlik);
            }

            mevcut.VeterinerId = musaitlik.VeterinerId;
            mevcut.Gun = musaitlik.Gun;
            mevcut.BaslangicSaati = musaitlik.BaslangicSaati;
            mevcut.BitisSaati = musaitlik.BitisSaati;

            await _context.SaveChangesAsync();

            TempData["Basari"] =
                "Veteriner müsaitliği başarıyla güncellendi.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var musaitlik = await _context.Musaitlikler
                .Include(m => m.Veteriner)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (musaitlik == null)
                return NotFound();

            return View(musaitlik);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var musaitlik = await _context.Musaitlikler.FindAsync(id);

            if (musaitlik == null)
                return NotFound();

            _context.Musaitlikler.Remove(musaitlik);

            await _context.SaveChangesAsync();

            TempData["Basari"] =
                "Veteriner müsaitliği başarıyla silindi.";

            return RedirectToAction(nameof(Index));
        }

        private async Task VeterinerleriYukle(int? seciliId = null)
        {
            var veterinerler = await _context.Veterinerler
                .OrderBy(v => v.AdSoyad)
                .ToListAsync();

            ViewBag.Veterinerler = new SelectList(
                veterinerler,
                "Id",
                "AdSoyad",
                seciliId);
        }
    }
}