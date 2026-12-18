using Microsoft.AspNetCore.Antiforgery;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using VeterinerKlinigi.Data;
using VeterinerKlinigi.Models;
using VeterinerKlinigi.Services;
using VeterinerKlinigi.DTOs;

namespace VeterinerKlinigi.Controllers.Api
{
    [ApiController]
    [Route("api/randevu")]
    [Authorize(Roles = "Admin,Veteriner,Üye")]
    public class RandevuApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly RandevuService _randevuService;

        public RandevuApiController(
            ApplicationDbContext context,
            RandevuService randevuService)
        {
            _context = context;
            _randevuService = randevuService;
        }

        [HttpGet]
        public async Task<IActionResult> GetRandevular()
        {
            var kullaniciId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(kullaniciId))
                return Unauthorized();

            var sorgu = _context.Randevular
                .AsNoTracking()
                .AsQueryable();

            if (!User.IsInRole("Admin"))
            {
                if (User.IsInRole("Veteriner"))
                {
                    sorgu = sorgu.Where(r =>
                        r.Veteriner.KullaniciId == kullaniciId);
                }
                else
                {
                    sorgu = sorgu.Where(r =>
                        r.EvcilHayvan.SahipId == kullaniciId);
                }
            }

            var kayitlar = await sorgu
                .OrderByDescending(r => r.TarihSaat)
                .Select(r => new
                {
                    r.Id,
                    EvcilHayvan = r.EvcilHayvan.Ad,
                    Veteriner = r.Veteriner.AdSoyad,
                    Hizmet = r.Hizmet.Ad,
                    r.TarihSaat,
                    r.Sure,
                    r.Ucret,
                    r.Durum
                })
                .ToListAsync();

            var sonuc = kayitlar.Select(r => new RandevuDto
            {
                Id = r.Id,
                EvcilHayvan = r.EvcilHayvan,
                Veteriner = r.Veteriner,
                Hizmet = r.Hizmet,
                TarihSaat = r.TarihSaat,
                Sure = r.Sure,
                Ucret = r.Ucret,
                Durum = r.Durum.ToString()
            });

            return Ok(sonuc);
        }

        [HttpGet("veterinerler")]
        public async Task<IActionResult> GetVeterinerler(
            [FromQuery] int hizmetId)
        {
            if (hizmetId <= 0)
                return BadRequest("Geçerli bir hizmet seçiniz.");

            var hizmetVarMi = await _context.Hizmetler
                .AnyAsync(h => h.Id == hizmetId);

            if (!hizmetVarMi)
                return NotFound("Hizmet bulunamadı.");

            var veterinerler = await _context.VeterinerHizmetler
                .AsNoTracking()
                .Where(vh => vh.HizmetId == hizmetId)
                .Select(vh => new VeterinerDto
                {
                    Id = vh.VeterinerId,
                    AdSoyad = vh.Veteriner.AdSoyad,
                    UzmanlikAlani = vh.Veteriner.UzmanlikAlani
                })
                .Distinct()
                .OrderBy(v => v.AdSoyad)
                .ToListAsync();

            return Ok(veterinerler);
        }

        [HttpGet("uygun-saatler")]
        public async Task<IActionResult> GetUygunSaatler(
            [FromQuery] int veterinerId,
            [FromQuery] int hizmetId,
            [FromQuery] DateTime tarih)
        {
            if (veterinerId <= 0 || hizmetId <= 0)
                return BadRequest(
                    "Veteriner ve hizmet seçiniz.");

            if (tarih.Date < DateTime.Today)
                return BadRequest(
                    "Geçmiş tarih seçilemez.");

            var saatler = await _randevuService
                .UygunSaatleriGetirAsync(
                    veterinerId,
                    hizmetId,
                    tarih);

            var sonuc = saatler.Select(s => new UygunSaatDto
            {
                TarihSaat = s.ToString("yyyy-MM-ddTHH:mm:ss"),
                Saat = s.ToString("HH:mm")
            });

            return Ok(sonuc);
        }

        [HttpGet("token")]
        [Authorize(Roles = "Üye")]
        public IActionResult GetToken(
            [FromServices] IAntiforgery antiforgery)
        {
            var token = antiforgery.GetAndStoreTokens(HttpContext);

            return Ok(new
            {
                token = token.RequestToken
            });
        }

        [HttpPost]
        [Authorize(Roles = "Üye")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateRandevu(
            [FromBody] RandevuRequest request)
        {
            var kullaniciId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(kullaniciId))
                return Unauthorized();

            var sonuc = await _randevuService.RandevuOlusturAsync(
                kullaniciId,
                request.EvcilHayvanId,
                request.VeterinerId,
                request.HizmetId,
                request.TarihSaat);

            if (!sonuc.Basarili)
            {
                return BadRequest(new
                {
                    mesaj = sonuc.Mesaj
                });
            }

            return StatusCode(201, new
            {
                mesaj = sonuc.Mesaj,
                randevuId = sonuc.RandevuId
            });
        }

        public class RandevuRequest
        {
            [Range(1, int.MaxValue)]
            public int EvcilHayvanId { get; set; }

            [Range(1, int.MaxValue)]
            public int VeterinerId { get; set; }

            [Range(1, int.MaxValue)]
            public int HizmetId { get; set; }

            public DateTime TarihSaat { get; set; }
        }
    }
}