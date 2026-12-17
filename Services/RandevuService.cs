using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Services
{
    public class RandevuService
    {
        private readonly ApplicationDbContext _context;

        public RandevuService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<DateTime>> UygunSaatleriGetirAsync(
            int veterinerId,
            int hizmetId,
            DateTime tarih)
        {
            var uygunSaatler = new List<DateTime>();

            tarih = tarih.Date;

            if (tarih < DateTime.Today ||
                tarih == DateTime.MaxValue.Date)
                return uygunSaatler;

            var hizmet = await _context.Hizmetler
                .FindAsync(hizmetId);

            if (hizmet == null || hizmet.Sure <= 0)
                return uygunSaatler;

            bool hizmetVeriliyorMu =
                await _context.VeterinerHizmetler.AnyAsync(v =>
                    v.VeterinerId == veterinerId &&
                    v.HizmetId == hizmetId);

            if (!hizmetVeriliyorMu)
                return uygunSaatler;

            var klinik = await _context.KlinikCalismaSaatleri
                .FirstOrDefaultAsync(k =>
                    k.Gun == tarih.DayOfWeek && k.AcikMi);

            if (klinik == null)
                return uygunSaatler;

            var musaitlikler = await _context.Musaitlikler
                .Where(m =>
                    m.VeterinerId == veterinerId &&
                    m.Gun == tarih.DayOfWeek)
                .ToListAsync();

            var sonrakiGun = tarih.AddDays(1);

            var randevular = await _context.Randevular
                .Where(r =>
                    r.VeterinerId == veterinerId &&
                    r.TarihSaat >= tarih &&
                    r.TarihSaat < sonrakiGun &&
                    r.Durum != RandevuDurumu.Reddedildi)
                .ToListAsync();

            foreach (var musaitlik in musaitlikler)
            {
                var baslangicSaati =
                    musaitlik.BaslangicSaati > klinik.AcilisSaati
                    ? musaitlik.BaslangicSaati
                    : klinik.AcilisSaati;

                var bitisSaati =
                    musaitlik.BitisSaati < klinik.KapanisSaati
                    ? musaitlik.BitisSaati
                    : klinik.KapanisSaati;

                var baslangic =
                    tarih.Add(baslangicSaati.ToTimeSpan());

                var bitis =
                    tarih.Add(bitisSaati.ToTimeSpan());

                for (var saat = baslangic;
                     saat.AddMinutes(hizmet.Sure) <= bitis;
                     saat = saat.AddMinutes(15))
                {
                    if (saat <= DateTime.Now)
                        continue;

                    var randevuBitis =
                        saat.AddMinutes(hizmet.Sure);

                    bool cakismaVarMi = randevular.Any(r =>
                        saat < r.TarihSaat.AddMinutes(r.Sure) &&
                        randevuBitis > r.TarihSaat);

                    if (!cakismaVarMi)
                    {
                        uygunSaatler.Add(saat);
                    }
                }
            }

            return uygunSaatler
                .Distinct()
                .OrderBy(s => s)
                .ToList();
        }
        public async Task<(bool Basarili, string Mesaj, int? RandevuId)>
    RandevuOlusturAsync(
        string kullaniciId,
        int evcilHayvanId,
        int veterinerId,
        int hizmetId,
        DateTime tarihSaat)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    System.Data.IsolationLevel.Serializable);

            if (string.IsNullOrWhiteSpace(kullaniciId))
            {
                return (false, "Kullanıcı doğrulanamadı.", null);
            }

            if (tarihSaat <= DateTime.Now)
            {
                return (false, "Geçmiş tarihe randevu alınamaz.", null);
            }

            var hayvan = await _context.EvcilHayvanlar
                .FirstOrDefaultAsync(h =>
                    h.Id == evcilHayvanId &&
                    h.SahipId == kullaniciId);

            if (hayvan == null)
            {
                return (false, "Geçerli bir evcil hayvan seçiniz.", null);
            }

            var hizmet = await _context.Hizmetler
                .FindAsync(hizmetId);

            if (hizmet == null)
            {
                return (false, "Hizmet bulunamadı.", null);
            }

            var uygunSaatler = await UygunSaatleriGetirAsync(
                veterinerId,
                hizmetId,
                tarihSaat.Date);

            if (!uygunSaatler.Contains(tarihSaat))
            {
                return (false, "Seçilen randevu saati uygun değildir.", null);
            }

            var randevuBitis = tarihSaat.AddMinutes(hizmet.Sure);

            var hayvanRandevulari = await _context.Randevular
                .Where(r =>
                    r.EvcilHayvanId == evcilHayvanId &&
                    r.TarihSaat >= tarihSaat.Date &&
                    r.TarihSaat < tarihSaat.Date.AddDays(1) &&
                    r.Durum != RandevuDurumu.Reddedildi)
                .ToListAsync();

            bool hayvanCakismasi = hayvanRandevulari.Any(r =>
                tarihSaat < r.TarihSaat.AddMinutes(r.Sure) &&
                randevuBitis > r.TarihSaat);

            if (hayvanCakismasi)
            {
                return (false,
                    "Evcil hayvanın bu saatlerde başka bir randevusu bulunmaktadır.",
                    null);
            }

            var randevu = new Randevu
            {
                EvcilHayvanId = evcilHayvanId,
                VeterinerId = veterinerId,
                HizmetId = hizmetId,
                TarihSaat = tarihSaat,
                Sure = hizmet.Sure,
                Ucret = hizmet.Ucret,
                Durum = RandevuDurumu.Bekliyor
            };

            _context.Randevular.Add(randevu);

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return (true,
                "Randevu başarıyla oluşturuldu.",
                randevu.Id);
        }
    }
}