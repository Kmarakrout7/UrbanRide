namespace PricingService.API.DTOs
{
    public class TarifDTO
    {
        public int TarifId { get; set; }

        public decimal PrixBase { get; set; }

        public decimal PrixParKm { get; set; }

        public decimal PrixParMinute { get; set; }

        public int ZoneId { get; set; }
    }
}