using Microsoft.EntityFrameworkCore;

namespace PricingService.API.Models
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(
            DbContextOptions<ApplicationContext> options)
            : base(options)
        {
        }

        public DbSet<Zone> Zones { get; set; }

        public DbSet<Tarif> Tarifs { get; set; }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Tarif>()
                .HasOne(t => t.Zone)
                .WithOne(z => z.Tarif)
                .HasForeignKey<Tarif>(t => t.ZoneId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}