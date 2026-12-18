using System.ComponentModel;
using System.Globalization;
using System.Security.Claims;
using System.Text.Json;
using ModelContextProtocol.Server;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Mcp
{
    [McpServerToolType]
    public class RandevuMcpTools
    {
        [McpServerTool(Name = "uygun_saatler")]
        [Description("Belirtilen veteriner, hizmet ve tarih için uygun randevu saatlerini getirir.")]
        public static async Task<string> UygunSaatler(
            RandevuService randevuService,
            ClaimsPrincipal kullanici,

            [Description("Veterinerin ID numarası")]
            int veterinerId,

            [Description("Hizmetin ID numarası")]
            int hizmetId,

            [Description("Randevu tarihi (yyyy-MM-dd)")]
            string tarih)
        {
            if (kullanici.Identity?.IsAuthenticated != true ||
                !kullanici.IsInRole("Üye"))
            {
                return "Bu işlem için üye girişi gereklidir.";
            }

            if (veterinerId <= 0 || hizmetId <= 0)
            {
                return "Geçerli veteriner ve hizmet ID numarası giriniz.";
            }

            if (!DateTime.TryParseExact(
                tarih,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var randevuTarihi))
            {
                return "Tarih yyyy-MM-dd formatında olmalıdır.";
            }

            var saatler = await randevuService
                .UygunSaatleriGetirAsync(
                    veterinerId,
                    hizmetId,
                    randevuTarihi);

            var sonuc = new
            {
                VeterinerId = veterinerId,
                HizmetId = hizmetId,
                Tarih = tarih,
                UygunSaatSayisi = saatler.Count,
                UygunSaatler = saatler.Select(s =>
                    s.ToString("HH:mm", CultureInfo.InvariantCulture))
                    .ToList()
            };

            return JsonSerializer.Serialize(sonuc);
        }

        [McpServerTool(Name = "randevu_olustur")]
        [Description("Giriş yapan üyenin kendi evcil hayvanı için yeni randevu oluşturur.")]
        public static async Task<string> RandevuOlustur(
            RandevuService randevuService,
            ClaimsPrincipal kullanici,

            [Description("Evcil hayvanın ID numarası")]
            int evcilHayvanId,

            [Description("Veterinerin ID numarası")]
            int veterinerId,

            [Description("Hizmetin ID numarası")]
            int hizmetId,

            [Description("Randevu tarihi ve saati (yyyy-MM-dd HH:mm)")]
            string tarihSaat)
        {
            if (kullanici.Identity?.IsAuthenticated != true ||
                !kullanici.IsInRole("Üye"))
            {
                return "Bu işlem için üye girişi gereklidir.";
            }

            var userId = kullanici.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return "Kullanıcı kimliği bulunamadı.";
            }

            if (evcilHayvanId <= 0 ||
                veterinerId <= 0 ||
                hizmetId <= 0)
            {
                return "Geçerli hayvan, veteriner ve hizmet ID numaraları giriniz.";
            }

            if (!DateTime.TryParseExact(
                tarihSaat,
                "yyyy-MM-dd HH:mm",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var randevuTarihi))
            {
                return "Tarih ve saat yyyy-MM-dd HH:mm formatında olmalıdır.";
            }

            var sonuc = await randevuService
                .RandevuOlusturAsync(
                    userId,
                    evcilHayvanId,
                    veterinerId,
                    hizmetId,
                    randevuTarihi);

            return JsonSerializer.Serialize(new
            {
                sonuc.Basarili,
                sonuc.Mesaj,
                sonuc.RandevuId
            });
        }
    }
}