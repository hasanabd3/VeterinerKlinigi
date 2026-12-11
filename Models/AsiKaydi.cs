using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models
{
    public class AsiKaydi
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Aşı adı zorunludur.")]
        [StringLength(100, ErrorMessage = "Aşı adı en fazla 100 karakter olabilir.")]
        [Display(Name = "Aşı Adı")]
        public string AsiAdi { get; set; } = string.Empty;

        [Required(ErrorMessage = "Aşı tarihi zorunludur.")]
        [DataType(DataType.Date)]
        [Display(Name = "Aşı Tarihi")]
        public DateTime AsiTarihi { get; set; }

        [Required(ErrorMessage = "Sonraki doz tarihi zorunludur.")]
        [DataType(DataType.Date)]
        [Display(Name = "Sonraki Doz Tarihi")]
        public DateTime SonrakiDozTarihi { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Lütfen bir hayvan seçiniz.")]
        [Display(Name = "Evcil Hayvan")]
        public int EvcilHayvanId { get; set; }

        public EvcilHayvan? EvcilHayvan { get; set; }
    }
}