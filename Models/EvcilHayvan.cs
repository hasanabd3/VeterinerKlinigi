using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace VeterinerKlinigi.Models
{
    public class EvcilHayvan
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Hayvan adı zorunludur.")]
        [StringLength(50)]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Hayvan türü zorunludur.")]
        [StringLength(50)]
        public string Tur { get; set; } = string.Empty;

        [Required(ErrorMessage = "Hayvan ırkı zorunludur.")]
        [StringLength(50)]
        public string Irk { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Doğum Tarihi")]
        public DateTime DogumTarihi { get; set; }

        [Required]
        [Range(0.01, 1000, ErrorMessage = "Geçerli bir kilo giriniz.")]
        public double Kilo { get; set; }

        [Required]
        public string SahipId { get; set; } = string.Empty;

        public IdentityUser? Sahip { get; set; }
    }
}