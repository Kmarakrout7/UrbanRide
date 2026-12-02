using System.ComponentModel.DataAnnotations;

namespace PricingService.API.DTOs
{
    public class TarifInputDTO
    {
        [Range(typeof(decimal), "0", "100000")]
        public decimal PrixBase { get; set; }

        [Range(typeof(decimal), "0", "100000")]
        public decimal PrixParKm { get; set; }

        [Range(typeof(decimal), "0", "100000")]
        public decimal PrixParMinute { get; set; }

        [Range(1, int.MaxValue)]
        public int ZoneId { get; set; }
    }
}