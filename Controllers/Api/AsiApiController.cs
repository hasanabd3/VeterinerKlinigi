using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using VeterinerKlinigi.Services;
using VeterinerKlinigi.DTOs;

namespace VeterinerKlinigi.Controllers.Api
{
    [ApiController]
    [Route("api/asi")]
    [Authorize(Roles = "Üye")]
    public class AsiApiController : ControllerBase
    {
        private readonly AsiService _asiService;
        private readonly UserManager<IdentityUser> _userManager;

        public AsiApiController(
            AsiService asiService,
            UserManager<IdentityUser> userManager)
        {
            _asiService = asiService;
            _userManager = userManager;
        }

        [HttpGet("takvim/{evcilHayvanId:int}")]
        public async Task<IActionResult> AsiTakvimi(
            int evcilHayvanId)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var asilar = await _asiService
                .AsiTakvimiGetirAsync(evcilHayvanId, userId);

            var sonuc = asilar.Select(a => new AsiDto
            {
                Id = a.Id,
                HayvanAdi = a.EvcilHayvan?.Ad,
                AsiAdi = a.AsiAdi,
                AsiTarihi = a.AsiTarihi,
                SonrakiDozTarihi = a.SonrakiDozTarihi
            });

            return Ok(sonuc);
        }

        [HttpGet("yaklasan")]
        public async Task<IActionResult> YaklasanAsilar()
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var asilar = await _asiService
                .YaklasanAsilariGetirAsync(userId);

            var sonuc = asilar.Select(a => new AsiDto
            {
                Id = a.Id,
                HayvanAdi = a.EvcilHayvan?.Ad,
                AsiAdi = a.AsiAdi,
                AsiTarihi = a.AsiTarihi,
                SonrakiDozTarihi = a.SonrakiDozTarihi
            });

            return Ok(sonuc);
        }
    }
}