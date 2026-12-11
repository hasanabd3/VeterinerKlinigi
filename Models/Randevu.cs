using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VeterinerKlinigi.Models
{
    public class Randevu
    {
        public int Id { get; set; }

        [Required]
        public int EvcilHayvanId { get; set; }

        public EvcilHayvan EvcilHayvan { get; set; } = null!;

        [Required]
        public int VeterinerId { get; set; }

        public Veteriner Veteriner { get; set; } = null!;

        [Required]
        public int HizmetId { get; set; }

        public Hizmet Hizmet { get; set; } = null!;

        [Required]
        public DateTime TarihSaat { get; set; }

        [Range(1, 480)]
        public int Sure { get; set; }

        [Range(0.01, 1000000)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Ucret { get; set; }

        public RandevuDurumu Durum { get; set; }
            = RandevuDurumu.Bekliyor;

        [StringLength(2000)]
        public string? MuayeneNotu { get; set; }
    }
}