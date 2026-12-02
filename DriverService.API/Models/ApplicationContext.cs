using Microsoft.EntityFrameworkCore;

namespace DriverService.API.Models
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(
            DbContextOptions<ApplicationContext> options)
            : base(options)
        {
        }

        public DbSet<Conducteur> Conducteurs { get; set; }

        public DbSet<Vehicule> Vehicules { get; set; }

        public DbSet<Affectation> Affectations { get; set; }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Affectation>()
                .HasKey(a => a.AffectationId);

            modelBuilder.Entity<Affectation>()
                .HasIndex(a => a.CourseId)
                .IsUnique();

            modelBuilder.Entity<Affectation>()
                .Property(a => a.Statut)
                .HasMaxLength(30)
                .IsRequired();

            modelBuilder.Entity<Affectation>()
                .HasIndex(a => a.ConducteurId)
                .IsUnique()
                .HasFilter(
                    "[Statut] = 'Active' AND " +
                    "[ConducteurId] IS NOT NULL");
        }
    }
}