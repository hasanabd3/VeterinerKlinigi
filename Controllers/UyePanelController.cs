using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers
{
    [Authorize(Roles = "Üye")]
    public class UyePanelController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public UyePanelController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            if (userId == null)
            {
                return Challenge();
            }

            var bugun = DateTime.Today;
            var sonTarih = bugun.AddDays(30);

            var hayvanlar = await _context.EvcilHayvanlar
                .Where(h => h.SahipId == userId)
                .ToListAsync();

            var asiSayisi = await _context.AsiKayitlari
                .CountAsync(a =>
                    a.EvcilHayvan!.SahipId == userId);

            var yaklasanAsilar = await _context.AsiKayitlari
                .Include(a => a.EvcilHayvan)
                .Where(a =>
                    a.EvcilHayvan!.SahipId == userId &&
                    a.SonrakiDozTarihi >= bugun &&
                    a.SonrakiDozTarihi <= sonTarih)
                .OrderBy(a => a.SonrakiDozTarihi)
                .ToListAsync();

            var model = new UyePanelViewModel
            {
                HayvanSayisi = hayvanlar.Count,
                AsiSayisi = asiSayisi,
                YaklasanAsiSayisi = yaklasanAsilar.Count,
                Hayvanlar = hayvanlar,
                YaklasanAsilar = yaklasanAsilar
            };

            return View(model);
        }
    }
}