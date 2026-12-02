namespace PricingService.API.DTOs
{
    public class ZoneDTO
    {
        public int ZoneId { get; set; }

        public string Nom { get; set; }
            = string.Empty;

        public string Ville { get; set; }
            = string.Empty;

        public string Description { get; set; }
            = string.Empty;
    }
}