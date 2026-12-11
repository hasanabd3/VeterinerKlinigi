using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinerKlinigi.Models
{
    public class Hizmet
    {
        public int Id { get; set; }

        [Display(Name = "Hizmet Adı")]
        [Required(ErrorMessage = "Hizmet adı zorunludur.")]
        [StringLength(100, ErrorMessage = "Hizmet adı en fazla 100 karakter olabilir.")]
        public string Ad { get; set; } = string.Empty;

        [Display(Name = "Açıklama")]
        [StringLength(500, ErrorMessage = "Açıklama en fazla 500 karakter olabilir.")]
        public string? Aciklama { get; set; }

        [Display(Name = "Süre (Dakika)")]
        [Required(ErrorMessage = "Süre zorunludur.")]
        [Range(1, 480, ErrorMessage = "Süre 1 ile 480 dakika arasında olmalıdır.")]
        public int Sure { get; set; }

        [Display(Name = "Ücret (TL)")]
        [Required(ErrorMessage = "Ücret zorunludur.")]
        [Range(0.01, 1000000, ErrorMessage = "Geçerli bir ücret giriniz.")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Ucret { get; set; }
    }
}