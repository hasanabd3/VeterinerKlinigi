using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Data;

public class VeterinerlerController : Controller
{
    private readonly ApplicationDbContext _context;

    public VeterinerlerController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Veterinerleri listeleme
    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        return View(await _context.Veterinerler.ToListAsync());
    }

    // Veteriner detaylari
    [AllowAnonymous]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var veteriner = await _context.Veterinerler
            .FirstOrDefaultAsync(m => m.Id == id);

        if (veteriner == null)
        {
            return NotFound();
        }

        return View(veteriner);
    }

    // Yeni veteriner ekleme sayfasi
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        return View();
    }

    // Yeni veteriner kaydetme
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("AdSoyad,UzmanlikAlani,Telefon,Email")]
        Veteriner veteriner)
    {
        if (ModelState.IsValid)
        {
            _context.Add(veteriner);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(veteriner);
    }

    // Veteriner duzenleme sayfasi
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var veteriner = await _context.Veterinerler.FindAsync(id);

        if (veteriner == null)
        {
            return NotFound();
        }

        return View(veteriner);
    }

    // Veteriner guncelleme
    [Authorize(Roles = "Admin")]
    [HttpPost, ActionName("Edit")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditConfirmed(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var veteriner = await _context.Veterinerler.FindAsync(id);

        if (veteriner == null)
        {
            return NotFound();
        }

        if (await TryUpdateModelAsync(
            veteriner,
            "",
            v => v.AdSoyad,
            v => v.UzmanlikAlani,
            v => v.Telefon,
            v => v.Email))
        {
            try
            {
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!VeterinerExists(veteriner.Id))
                {
                    return NotFound();
                }

                throw;
            }
        }

        return View("Edit", veteriner);
    }

    // Veteriner silme sayfasi
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var veteriner = await _context.Veterinerler
            .FirstOrDefaultAsync(m => m.Id == id);

        if (veteriner == null)
        {
            return NotFound();
        }

        return View(veteriner);
    }

    // Veteriner silme islemi
    [Authorize(Roles = "Admin")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var veteriner = await _context.Veterinerler.FindAsync(id);

        if (veteriner == null)
        {
            return NotFound();
        }

        bool kullaniliyor =
            await _context.Randevular
                .AnyAsync(r => r.VeterinerId == veteriner.Id)
            ||
            await _context.VeterinerHizmetler
                .AnyAsync(v => v.VeterinerId == veteriner.Id)
            ||
            await _context.Musaitlikler
                .AnyAsync(m => m.VeterinerId == veteriner.Id);

        if (kullaniliyor)
        {
            TempData["Hata"] =
                "Bu veteriner ilişkili kayıtlar nedeniyle silinemez.";

            return RedirectToAction(nameof(Index));
        }

        _context.Veterinerler.Remove(veteriner);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private bool VeterinerExists(int? id)
    {
        return _context.Veterinerler.Any(e => e.Id == id);
    }
}