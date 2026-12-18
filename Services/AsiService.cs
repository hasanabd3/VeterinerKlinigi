using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Services
{
    public class AsiService
    {
        private readonly ApplicationDbContext _context;

        public AsiService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Kullanıcının erişebileceği hayvanlar
        private IQueryable<EvcilHayvan> YetkiliHayvanSorgusu(
            string kullaniciId,
            bool adminMi,
            bool veterinerMi)
        {
            var sorgu = _context.EvcilHayvanlar
                .AsNoTracking()
                .AsQueryable();

            if (adminMi)
            {
                return sorgu;
            }

            if (veterinerMi)
            {
                return sorgu.Where(h =>
                    _context.Randevular.Any(r =>
                        r.EvcilHayvanId == h.Id &&
                        r.Veteriner != null &&
                        r.Veteriner.KullaniciId == kullaniciId &&
                        r.Durum == RandevuDurumu.Tamamlandi));
            }

            return sorgu.Where(h =>
                h.SahipId == kullaniciId);
        }

        // Yetkili hayvanların listesini getirir
        public async Task<List<EvcilHayvan>>
            YetkiliHayvanlariGetirAsync(
                string kullaniciId,
                bool adminMi,
                bool veterinerMi)
        {
            return await YetkiliHayvanSorgusu(
                    kullaniciId,
                    adminMi,
                    veterinerMi)
                .OrderBy(h => h.Ad)
                .ToListAsync();
        }

        // Belirli bir hayvana erişim kontrolü
        public async Task<bool> HayvanaErisimVarMiAsync(
            int evcilHayvanId,
            string kullaniciId,
            bool adminMi,
            bool veterinerMi)
        {
            return await YetkiliHayvanSorgusu(
                    kullaniciId,
                    adminMi,
                    veterinerMi)
                .AnyAsync(h => h.Id == evcilHayvanId);
        }

        // Kullanıcının erişebileceği aşı kayıtları
        private IQueryable<AsiKaydi> YetkiliSorgu(
            string kullaniciId,
            bool adminMi,
            bool veterinerMi = false)
        {
            var sorgu = _context.AsiKayitlari
                .AsNoTracking()
                .Include(a => a.EvcilHayvan)
                .AsQueryable();

            if (adminMi)
            {
                return sorgu;
            }

            var yetkiliHayvanlar = YetkiliHayvanSorgusu(
                kullaniciId,
                adminMi,
                veterinerMi);

            return sorgu.Where(a =>
                yetkiliHayvanlar.Any(h =>
                    h.Id == a.EvcilHayvanId));
        }

        // Aşı kayıtlarını listeleme
        public async Task<List<AsiKaydi>> AsilariGetirAsync(
            string kullaniciId,
            bool adminMi,
            bool veterinerMi = false)
        {
            return await YetkiliSorgu(
                    kullaniciId,
                    adminMi,
                    veterinerMi)
                .OrderBy(a => a.SonrakiDozTarihi)
                .ToListAsync();
        }

        // Aşı detaylarını getirme
        public async Task<AsiKaydi?> AsiDetayGetirAsync(
            int id,
            string kullaniciId,
            bool adminMi,
            bool veterinerMi = false)
        {
            return await YetkiliSorgu(
                    kullaniciId,
                    adminMi,
                    veterinerMi)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        // Üyenin kendi hayvanının aşı takvimi
        public async Task<List<AsiKaydi>> AsiTakvimiGetirAsync(
            int evcilHayvanId,
            string kullaniciId)
        {
            return await YetkiliSorgu(kullaniciId, false)
                .Where(a => a.EvcilHayvanId == evcilHayvanId)
                .OrderByDescending(a => a.AsiTarihi)
                .ToListAsync();
        }

        // Önümüzdeki 30 günün aşıları
        public async Task<List<AsiKaydi>> YaklasanAsilariGetirAsync(
            string kullaniciId,
            bool adminMi = false,
            bool veterinerMi = false)
        {
            var bugun = DateTime.Today;
            var sonTarih = bugun.AddDays(30);

            return await YetkiliSorgu(
                    kullaniciId,
                    adminMi,
                    veterinerMi)
                .Where(a =>
                    a.SonrakiDozTarihi >= bugun &&
                    a.SonrakiDozTarihi <= sonTarih)
                .OrderBy(a => a.SonrakiDozTarihi)
                .ToListAsync();
        }
    }
}