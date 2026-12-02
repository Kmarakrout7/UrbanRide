using RideService.Domain.Enums;

namespace RideService.Application.DTOs
{
    public class CourseDTO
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

        public DateTime? DateFin { get; set; }

        public StatutCourse Statut { get; set; }

        public bool PaiementEffectue { get; set; }
    }
}