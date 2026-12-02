using System.ComponentModel.DataAnnotations;

namespace PricingService.API.Models
{
    public class Zone
    {
        [Key]
        public int ZoneId { get; set; }

        [Required]
        [StringLength(100)]
        public string Nom { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Ville { get; set; } = string.Empty;

        [StringLength(250)]
        public string Description { get; set; }
            = string.Empty;

        public Tarif? Tarif { get; set; }
    }
}