using Microsoft.EntityFrameworkCore;

namespace PaymentService.API.Models
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(
            DbContextOptions<ApplicationContext> options)
            : base(options)
        {
        }

        public DbSet<Paiement> Paiements { get; set; }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Paiement>()
                .HasIndex(p => p.CourseId)
                .IsUnique();
        }
    }
}