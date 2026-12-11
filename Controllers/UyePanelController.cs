using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Controllers
{
    [Authorize(Roles = "Üye")]
    public class UyePanelController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly AsiService _asiService;

        public UyePanelController(
            ApplicationDbContext context,
            UserManager<IdentityUser> userManager,
            AsiService asiService)
        {
            _context = context;
            _userManager = userManager;
            _asiService = asiService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            if (userId == null)
            {
                return Challenge();
            }

            var hayvanlar = await _context.EvcilHayvanlar
                .Where(h => h.SahipId == userId)
                .ToListAsync();

            var asiSayisi = await _context.AsiKayitlari
                .CountAsync(a =>
                    a.EvcilHayvan!.SahipId == userId);

            var yaklasanAsilar = await _asiService
                .YaklasanAsilariGetirAsync(userId);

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