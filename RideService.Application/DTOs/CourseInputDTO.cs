using System.ComponentModel.DataAnnotations;

namespace RideService.Application.DTOs
{
    public class CourseInputDTO
    {
        [Required]
        [StringLength(450)]
        public string PassagerId { get; set; }
            = string.Empty;

        [Range(1, int.MaxValue)]
        public int ZoneId { get; set; }

        [Required]
        [StringLength(200)]
        public string AdresseDepart { get; set; }
            = string.Empty;

        [Required]
        [StringLength(200)]
        public string AdresseArrivee { get; set; }
            = string.Empty;

        [Range(typeof(decimal), "0.01", "500",
            ParseLimitsInInvariantCulture = true,
            ConvertValueInInvariantCulture = true)]
        public decimal DistanceKm { get; set; }

        [Range(1, 1440)]
        public int DureeMinutes { get; set; }
    }
}