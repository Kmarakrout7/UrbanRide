using System.ComponentModel.DataAnnotations;

namespace PricingService.API.DTOs
{
    public class ZoneInputDTO
    {
        [Required]
        [StringLength(100)]
        public string Nom { get; set; }
            = string.Empty;

        [Required]
        [StringLength(100)]
        public string Ville { get; set; }
            = string.Empty;

        [StringLength(250)]
        public string Description { get; set; }
            = string.Empty;
    }
}