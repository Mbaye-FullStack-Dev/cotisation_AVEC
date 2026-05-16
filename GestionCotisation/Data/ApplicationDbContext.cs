using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using GestionCotisation.Models;

namespace GestionCotisation.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // ✅ Tables de ta base
        public DbSet<Member> Members { get; set; }
        public DbSet<Cotisation> Cotisations { get; set; }
        public DbSet<Paiement> Paiements { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Ensure decimals have proper precision to avoid truncation
            modelBuilder.Entity<Cotisation>().Property(c => c.Montant).HasPrecision(18, 2);
            modelBuilder.Entity<Paiement>().Property(p => p.Montant).HasPrecision(18, 2);
        }
    }
}