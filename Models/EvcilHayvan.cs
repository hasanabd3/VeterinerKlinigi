using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace VeterinerKlinigi.Models
{
    public class EvcilHayvan
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Hayvan adı zorunludur.")]
        [StringLength(50, ErrorMessage = "Hayvan adı en fazla 50 karakter olabilir.")]
        public string Ad { get; set; } = string.Empty;

        [Required(ErrorMessage = "Hayvan türü zorunludur.")]
        [StringLength(50, ErrorMessage = "Hayvan türü en fazla 50 karakter olabilir.")]
        public string Tur { get; set; } = string.Empty;

        [Required(ErrorMessage = "Hayvan ırkı zorunludur.")]
        [StringLength(50, ErrorMessage = "Hayvan ırkı en fazla 50 karakter olabilir.")]
        public string Irk { get; set; } = string.Empty;

        [Required(ErrorMessage = "Doğum tarihi zorunludur.")]
        [DataType(DataType.Date)]
        [Display(Name = "Doğum Tarihi")]
        public DateTime DogumTarihi { get; set; }

        [Required(ErrorMessage = "Kilo bilgisi zorunludur.")]
        [Range(0.01, 1000, ErrorMessage = "Geçerli bir kilo giriniz.")]
        public double Kilo { get; set; }

        [Required]
        public string SahipId { get; set; } = string.Empty;

        public IdentityUser? Sahip { get; set; }
    }
}