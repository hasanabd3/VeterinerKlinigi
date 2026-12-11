using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Data;

public class HizmetlerController : Controller
{
    private readonly ApplicationDbContext _context;

    public HizmetlerController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Hizmetleri listeleme
    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        return View(await _context.Hizmetler.ToListAsync());
    }

    // Hizmet detaylari
    [AllowAnonymous]
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var hizmet = await _context.Hizmetler
            .FirstOrDefaultAsync(m => m.Id == id);

        if (hizmet == null)
        {
            return NotFound();
        }

        return View(hizmet);
    }

    // Yeni hizmet ekleme sayfasi
    [Authorize(Roles = "Admin")]
    public IActionResult Create()
    {
        return View();
    }

    // Yeni hizmet kaydetme
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Ad,Aciklama,Sure,Ucret")] Hizmet hizmet)
    {
        if (ModelState.IsValid)
        {
            _context.Add(hizmet);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        return View(hizmet);
    }

    // Hizmet duzenleme sayfasi
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var hizmet = await _context.Hizmetler.FindAsync(id);

        if (hizmet == null)
        {
            return NotFound();
        }

        return View(hizmet);
    }

    // Hizmet guncelleme
    [Authorize(Roles = "Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(
        int? id,
        [Bind("Id,Ad,Aciklama,Sure,Ucret")] Hizmet hizmet)
    {
        if (id != hizmet.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(hizmet);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!HizmetExists(hizmet.Id))
                {
                    return NotFound();
                }

                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        return View(hizmet);
    }

    // Hizmet silme sayfasi
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var hizmet = await _context.Hizmetler
            .FirstOrDefaultAsync(m => m.Id == id);

        if (hizmet == null)
        {
            return NotFound();
        }

        return View(hizmet);
    }

    // Hizmet silme islemi
    [Authorize(Roles = "Admin")]
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var hizmet = await _context.Hizmetler.FindAsync(id);

        if (hizmet == null)
        {
            return NotFound();
        }

        bool kullaniliyor =
            await _context.Randevular
                .AnyAsync(r => r.HizmetId == hizmet.Id)
            ||
            await _context.VeterinerHizmetler
                .AnyAsync(v => v.HizmetId == hizmet.Id);

        if (kullaniliyor)
        {
            TempData["Hata"] =
                "Bu hizmet kullanıldığı için silinemez.";

            return RedirectToAction(nameof(Index));
        }

        _context.Hizmetler.Remove(hizmet);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private bool HizmetExists(int? id)
    {
        return _context.Hizmetler.Any(e => e.Id == id);
    }
}