using Microsoft.EntityFrameworkCore;
using RideService.Domain.Entities;

namespace RideService.Infrastructure.Persistence
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(
            DbContextOptions<ApplicationContext> options)
            : base(options)
        {
        }

        public DbSet<Course> Courses { get; set; }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Course>(entity =>
            {
                entity.HasKey(c => c.CourseId);

                entity.Property(c => c.PassagerId)
                    .IsRequired()
                    .HasMaxLength(450);

                entity.Property(c => c.AdresseDepart)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(c => c.AdresseArrivee)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(c => c.DistanceKm)
                    .HasPrecision(10, 2);

                entity.Property(c => c.PrixEstime)
                    .HasPrecision(18, 3);

                entity.Property(c => c.Statut)
                    .HasConversion<string>()
                    .HasMaxLength(30);

                entity.HasIndex(c => c.PassagerId);

                entity.HasIndex(c => c.ConducteurId);

                entity.Property<byte[]>("RowVersion")
                    .IsRowVersion();
            });
        }
    }
}