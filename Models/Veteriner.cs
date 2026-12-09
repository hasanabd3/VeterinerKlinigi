using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace VeterinerKlinigi.Models
{
    public class Veteriner
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string AdSoyad { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string UzmanlikAlani { get; set; } = string.Empty;

        [Phone]
        [StringLength(20)]
        public string? Telefon { get; set; }

        [EmailAddress]
        [StringLength(100)]
        public string? Email { get; set; }

        public string? KullaniciId { get; set; }

        public IdentityUser? Kullanici { get; set; }
    }
}