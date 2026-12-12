using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class VeterinerHizmetlerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VeterinerHizmetlerController(
            ApplicationDbContext context)
        {
            _context = context;
        }

        // Veterinerleri listeleme
        public async Task<IActionResult> Index()
        {
            var veterinerler = await _context.Veterinerler
                .OrderBy(v => v.AdSoyad)
                .ToListAsync();

            return View(veterinerler);
        }

        // Veterinerin hizmetlerini düzenleme
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var veteriner = await _context.Veterinerler
                .FindAsync(id);

            if (veteriner == null)
            {
                return NotFound();
            }

            ViewBag.Hizmetler = await _context.Hizmetler
                .OrderBy(h => h.Ad)
                .ToListAsync();

            ViewBag.SeciliHizmetler =
                await _context.VeterinerHizmetler
                .Where(vh => vh.VeterinerId == id)
                .Select(vh => vh.HizmetId)
                .ToListAsync();

            return View(veteriner);
        }

        // Seçilen hizmetleri kaydetme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id, int[]? seciliHizmetler)
        {
            var veteriner = await _context.Veterinerler
                .FindAsync(id);

            if (veteriner == null)
            {
                return NotFound();
            }

            var secilenler = (seciliHizmetler ?? Array.Empty<int>())
                .Distinct()
                .ToList();

            var gecerliHizmetler = await _context.Hizmetler
                .Where(h => secilenler.Contains(h.Id))
                .Select(h => h.Id)
                .ToListAsync();

            if (gecerliHizmetler.Count != secilenler.Count)
            {
                TempData["Hata"] = "Geçersiz hizmet seçimi.";

                return RedirectToAction(nameof(Edit), new { id });
            }

            var mevcutHizmetler = await _context.VeterinerHizmetler
                .Where(vh => vh.VeterinerId == id)
                .ToListAsync();

            var silinecekler = mevcutHizmetler
                .Where(vh => !secilenler.Contains(vh.HizmetId))
                .ToList();

            _context.VeterinerHizmetler.RemoveRange(silinecekler);

            foreach (var hizmetId in secilenler)
            {
                if (!mevcutHizmetler.Any(
                    vh => vh.HizmetId == hizmetId))
                {
                    _context.VeterinerHizmetler.Add(
                        new VeterinerHizmet
                        {
                            VeterinerId = id,
                            HizmetId = hizmetId
                        });
                }
            }

            await _context.SaveChangesAsync();

            TempData["Basari"] =
                "Veteriner hizmetleri başarıyla güncellendi.";

            return RedirectToAction(nameof(Index));
        }
    }
}