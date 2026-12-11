using System.ComponentModel;
using System.Security.Claims;
using System.Text.Json;
using ModelContextProtocol.Server;
using VeterinerKlinigi.Services;

namespace VeterinerKlinigi.Mcp
{
    [McpServerToolType]
    public class AsiMcpTools
    {
        [McpServerTool(Name = "asi_takvimi")]
        [Description("Üyenin kendi evcil hayvanına ait aşı takvimini getirir.")]
        public static async Task<string> AsiTakvimi(
            AsiService asiService,
            ClaimsPrincipal kullanici,
            [Description("Evcil hayvanın ID numarası")]
            int evcilHayvanId)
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

            var asilar = await asiService
                .AsiTakvimiGetirAsync(evcilHayvanId, userId);

            var sonuc = asilar.Select(a => new
            {
                HayvanAdi = a.EvcilHayvan?.Ad,
                a.AsiAdi,
                a.AsiTarihi,
                a.SonrakiDozTarihi
            });

            return JsonSerializer.Serialize(sonuc);
        }
    }
}