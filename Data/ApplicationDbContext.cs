using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VeterinerKlinigi.Models;

namespace VeterinerKlinigi.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<EvcilHayvan> EvcilHayvanlar { get; set; }

        public DbSet<AsiKaydi> AsiKayitlari { get; set; }
    }
}
