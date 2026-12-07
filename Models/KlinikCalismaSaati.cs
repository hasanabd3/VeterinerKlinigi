using System.ComponentModel.DataAnnotations;

namespace VeterinerKlinigi.Models
{
    public class KlinikCalismaSaati
    {
        public int Id { get; set; }

        [Required]
        public DayOfWeek Gun { get; set; }

        [Required]
        public TimeOnly AcilisSaati { get; set; }

        [Required]
        public TimeOnly KapanisSaati { get; set; }

        public bool AcikMi { get; set; } = true;
    }
}