namespace RideService.Application.DTOs
{
    public class EstimationDTO
    {
        public int ZoneId { get; set; }

        public decimal DistanceKm { get; set; }

        public int DureeMinutes { get; set; }

        public decimal PrixEstime { get; set; }
    }
}