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

            // Üyenin evcil hayvanları
            var hayvanlar = await _context.EvcilHayvanlar
                .Where(h => h.SahipId == userId)
                .ToListAsync();

            // Toplam aşı sayısı
            var asiSayisi = await _context.AsiKayitlari
                .CountAsync(a =>
                    a.EvcilHayvan!.SahipId == userId);

            // Yaklaşan aşılar
            var yaklasanAsilar = await _asiService
                .YaklasanAsilariGetirAsync(userId);

            // Sadece giriş yapan üyeye ait randevular
            var randevular = _context.Randevular
                .AsNoTracking()
                .Where(r =>
                    r.EvcilHayvan!.SahipId == userId);

            // Toplam randevu sayısı
            var randevuSayisi = await randevular.CountAsync();

            var simdi = DateTime.Now;

            // Yaklaşan aktif randevular
            var yaklasanRandevular = await randevular
                .Include(r => r.EvcilHayvan)
                .Include(r => r.Veteriner)
                .Include(r => r.Hizmet)
                .Where(r =>
                    r.TarihSaat >= simdi &&
                    (r.Durum == RandevuDurumu.Bekliyor ||
                     r.Durum == RandevuDurumu.Onaylandi))
                .OrderBy(r => r.TarihSaat)
                .ToListAsync();

            var model = new UyePanelViewModel
            {
                HayvanSayisi = hayvanlar.Count,
                AsiSayisi = asiSayisi,
                YaklasanAsiSayisi = yaklasanAsilar.Count,
                Hayvanlar = hayvanlar,
                YaklasanAsilar = yaklasanAsilar,

                RandevuSayisi = randevuSayisi,
                YaklasanRandevuSayisi = yaklasanRandevular.Count,
                YaklasanRandevular = yaklasanRandevular
            };

            return View(model);
        }
    }
}