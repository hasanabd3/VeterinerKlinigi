using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RaporlarController : Controller
    {
        private readonly ApplicationDbContext _context;

        public RaporlarController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(
            DateTime? baslangic,
            DateTime? bitis)
        {
            if (!ModelState.IsValid)
                return BadRequest("Geçerli bir tarih giriniz.");

            if (baslangic.HasValue && bitis.HasValue &&
                baslangic.Value.Date > bitis.Value.Date)
            {
                return BadRequest(
                    "Başlangıç tarihi bitiş tarihinden büyük olamaz.");
            }

            var sorgu = _context.Randevular
                .AsNoTracking()
                .AsQueryable();

            // Tarih filtreleme
            if (baslangic.HasValue)
            {
                sorgu = sorgu.Where(r =>
                    r.TarihSaat.Date >= baslangic.Value.Date);
            }

            if (bitis.HasValue)
            {
                sorgu = sorgu.Where(r =>
                    r.TarihSaat.Date <= bitis.Value.Date);
            }

            // Randevu durum istatistikleri
            var durumlar = await sorgu
                .GroupBy(r => r.Durum)
                .Select(g => new
                {
                    Durum = g.Key,
                    Adet = g.Count()
                })
                .ToDictionaryAsync(g => g.Durum, g => g.Adet);

            // Tamamlanan randevuların toplam ücreti
            var toplamGelir = await sorgu
                .Where(r => r.Durum == RandevuDurumu.Tamamlandi)
                .SumAsync(r => (decimal?)r.Ucret) ?? 0;

            // En çok talep edilen hizmetler
            var hizmetRaporu = await sorgu
                .GroupBy(r => new
                {
                    r.HizmetId,
                    r.Hizmet.Ad
                })
                .Select(g => new RaporSatiri
                {
                    Ad = g.Key.Ad,
                    Adet = g.Count()
                })
                .OrderByDescending(g => g.Adet)
                .ToListAsync();

            // Veteriner randevu istatistikleri
            var veterinerRaporu = await sorgu
                .GroupBy(r => new
                {
                    r.VeterinerId,
                    r.Veteriner.AdSoyad
                })
                .Select(g => new RaporSatiri
                {
                    Ad = g.Key.AdSoyad,
                    Adet = g.Count()
                })
                .OrderByDescending(g => g.Adet)
                .ToListAsync();

            var model = new RaporViewModel
            {
                Baslangic = baslangic,
                Bitis = bitis,

                ToplamRandevu = durumlar.Values.Sum(),

                BekleyenRandevu = durumlar.GetValueOrDefault(
                    RandevuDurumu.Bekliyor),

                OnaylananRandevu = durumlar.GetValueOrDefault(
                    RandevuDurumu.Onaylandi),

                ReddedilenRandevu = durumlar.GetValueOrDefault(
                    RandevuDurumu.Reddedildi),

                TamamlananRandevu = durumlar.GetValueOrDefault(
                    RandevuDurumu.Tamamlandi),

                ToplamGelir = toplamGelir,

                HizmetRaporu = hizmetRaporu,

                VeterinerRaporu = veterinerRaporu
            };

            return View(model);
        }
    }

    public class RaporViewModel
    {
        public DateTime? Baslangic { get; set; }

        public DateTime? Bitis { get; set; }

        public int ToplamRandevu { get; set; }

        public int BekleyenRandevu { get; set; }

        public int OnaylananRandevu { get; set; }

        public int ReddedilenRandevu { get; set; }

        public int TamamlananRandevu { get; set; }

        public decimal ToplamGelir { get; set; }

        public List<RaporSatiri> HizmetRaporu { get; set; }
            = new();

        public List<RaporSatiri> VeterinerRaporu { get; set; }
            = new();
    }

    public class RaporSatiri
    {
        public string Ad { get; set; } = string.Empty;

        public int Adet { get; set; }
    }
}