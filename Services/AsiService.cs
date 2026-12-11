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

        // Kullanıcının erişebileceği aşı kayıtları
        private IQueryable<AsiKaydi> YetkiliSorgu(
            string kullaniciId, bool adminMi)
        {
            var sorgu = _context.AsiKayitlari
                .AsNoTracking()
                .Include(a => a.EvcilHayvan)
                .AsQueryable();

            if (!adminMi)
            {
                sorgu = sorgu.Where(a =>
                    a.EvcilHayvan != null &&
                    a.EvcilHayvan.SahipId == kullaniciId);
            }

            return sorgu;
        }

        // Aşı kayıtlarını listeleme
        public async Task<List<AsiKaydi>> AsilariGetirAsync(
            string kullaniciId, bool adminMi)
        {
            return await YetkiliSorgu(kullaniciId, adminMi)
                .OrderBy(a => a.SonrakiDozTarihi)
                .ToListAsync();
        }

        // Aşı detaylarını getirme
        public async Task<AsiKaydi?> AsiDetayGetirAsync(
            int id, string kullaniciId, bool adminMi)
        {
            return await YetkiliSorgu(kullaniciId, adminMi)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        // Belirli bir hayvanın aşı takvimi
        public async Task<List<AsiKaydi>> AsiTakvimiGetirAsync(
            int evcilHayvanId, string kullaniciId)
        {
            return await YetkiliSorgu(kullaniciId, false)
                .Where(a => a.EvcilHayvanId == evcilHayvanId)
                .OrderByDescending(a => a.AsiTarihi)
                .ToListAsync();
        }

        // Önümüzdeki 30 günün aşıları
        public async Task<List<AsiKaydi>> YaklasanAsilariGetirAsync(
            string kullaniciId, bool adminMi = false)
        {
            var bugun = DateTime.Today;
            var sonTarih = bugun.AddDays(30);

            return await YetkiliSorgu(kullaniciId, adminMi)
                .Where(a =>
                    a.SonrakiDozTarihi >= bugun &&
                    a.SonrakiDozTarihi <= sonTarih)
                .OrderBy(a => a.SonrakiDozTarihi)
                .ToListAsync();
        }
    }
}