using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers
{
    [Authorize(Roles = "Üye")]
    public class EvcilHayvanController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public EvcilHayvanController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Hayvanları listeleme
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var hayvanlar = await _context.EvcilHayvanlar
                .Where(h => h.SahipId == userId)
                .ToListAsync();

            return View(hayvanlar);
        }

        // Hayvan detaylarını görüntüleme
        public async Task<IActionResult> Details(int id)
        {
            var userId = _userManager.GetUserId(User);

            var hayvan = await _context.EvcilHayvanlar
                .FirstOrDefaultAsync(h =>
                    h.Id == id && h.SahipId == userId);

            if (hayvan == null)
            {
                return NotFound();
            }

            return View(hayvan);
        }
        // Hayvan ekleme sayfasını açma
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // Yeni hayvanı kaydetme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Ad,Tur,Irk,DogumTarihi,Kilo")] EvcilHayvan hayvan)
        {
            var userId = _userManager.GetUserId(User);

            if (userId == null)
            {
                return Challenge();
            }

            hayvan.SahipId = userId;

            ModelState.Remove(nameof(EvcilHayvan.SahipId));

            if (hayvan.DogumTarihi > DateTime.Today)
            {
                ModelState.AddModelError(
                    "DogumTarihi",
                    "Doğum tarihi gelecekte olamaz.");
            }

            if (ModelState.IsValid)
            {
                _context.EvcilHayvanlar.Add(hayvan);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(hayvan);
        }

        // Hayvan düzenleme sayfasını açma
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var userId = _userManager.GetUserId(User);

            var hayvan = await _context.EvcilHayvanlar
                .FirstOrDefaultAsync(h =>
                    h.Id == id && h.SahipId == userId);

            if (hayvan == null)
            {
                return NotFound();
            }

            return View(hayvan);
        }

        // Düzenlenen bilgileri kaydetme
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Ad,Tur,Irk,DogumTarihi,Kilo")] EvcilHayvan model)
        {
            var userId = _userManager.GetUserId(User);

            var hayvan = await _context.EvcilHayvanlar
                .FirstOrDefaultAsync(h =>
                    h.Id == id && h.SahipId == userId);

            if (hayvan == null)
            {
                return NotFound();
            }

            ModelState.Remove(nameof(EvcilHayvan.SahipId));

            if (model.DogumTarihi > DateTime.Today)
            {
                ModelState.AddModelError(
                    "DogumTarihi",
                    "Doğum tarihi gelecekte olamaz.");
            }

            if (ModelState.IsValid)
            {
                hayvan.Ad = model.Ad;
                hayvan.Tur = model.Tur;
                hayvan.Irk = model.Irk;
                hayvan.DogumTarihi = model.DogumTarihi;
                hayvan.Kilo = model.Kilo;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            model.Id = id;

            return View(model);
        }
        // Hayvan silme onay sayfasını açma
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = _userManager.GetUserId(User);

            var hayvan = await _context.EvcilHayvanlar
                .FirstOrDefaultAsync(h =>
                    h.Id == id && h.SahipId == userId);

            if (hayvan == null)
            {
                return NotFound();
            }

            return View(hayvan);
        }

        // Hayvanı veritabanından silme
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = _userManager.GetUserId(User);

            var hayvan = await _context.EvcilHayvanlar
                .FirstOrDefaultAsync(h =>
                    h.Id == id && h.SahipId == userId);

            if (hayvan == null)
            {
                return NotFound();
            }

            _context.EvcilHayvanlar.Remove(hayvan);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


    }
}