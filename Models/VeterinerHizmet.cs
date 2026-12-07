using Microsoft.EntityFrameworkCore;

namespace VeterinerKlinigi.Models
{
    [Index(nameof(VeterinerId), nameof(HizmetId), IsUnique = true)]
    public class VeterinerHizmet
    {
        public int Id { get; set; }

        public int VeterinerId { get; set; }

        public Veteriner Veteriner { get; set; } = null!;

        public int HizmetId { get; set; }

        public Hizmet Hizmet { get; set; } = null!;
    }
}