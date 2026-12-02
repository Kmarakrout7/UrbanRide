using RideService.Domain.Enums;

namespace RideService.Domain.Entities
{
    public class Course
    {
        public int CourseId { get; set; }

        public string PassagerId { get; set; }
            = string.Empty;

        public int? ConducteurId { get; set; }

        public int ZoneId { get; set; }

        public string AdresseDepart { get; set; }
            = string.Empty;

        public string AdresseArrivee { get; set; }
            = string.Empty;

        public decimal DistanceKm { get; set; }

        public int DureeMinutes { get; set; }

        public decimal PrixEstime { get; set; }

        public DateTime DateDemande { get; set; }
            = DateTime.UtcNow;

        public DateTime? DateFin { get; set; }

        public StatutCourse Statut { get; set; }
            = StatutCourse.EnAttente;

        public bool PaiementEffectue { get; set; }
            = false;
    }
}