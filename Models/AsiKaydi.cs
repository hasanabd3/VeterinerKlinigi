using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models
{
    public class AsiKaydi
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Aşı adı zorunludur.")]
        [StringLength(100)]
        [Display(Name = "Aşı Adı")]
        public string AsiAdi { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Aşı Tarihi")]
        public DateTime AsiTarihi { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Sonraki Doz Tarihi")]
        public DateTime SonrakiDozTarihi { get; set; }

        public int EvcilHayvanId { get; set; }

        public EvcilHayvan? EvcilHayvan { get; set; }
    }
}