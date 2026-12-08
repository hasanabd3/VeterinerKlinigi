using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Data
{
    public class ApplicationDbContext(
        DbContextOptions<ApplicationDbContext> options)
        : IdentityDbContext(options)
    {
        public DbSet<Hizmet> Hizmetler { get; set; }

        public DbSet<Veteriner> Veterinerler { get; set; }

        public DbSet<VeterinerHizmet> VeterinerHizmetler { get; set; }

        public DbSet<KlinikCalismaSaati> KlinikCalismaSaatleri { get; set; }

        public DbSet<Musaitlik> Musaitlikler { get; set; }

        public DbSet<Randevu> Randevular { get; set; }
    }
}