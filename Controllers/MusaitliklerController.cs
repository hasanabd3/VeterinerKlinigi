using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;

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
    }
}