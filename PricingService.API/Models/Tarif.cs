using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PricingService.API.Models
{
    public class Tarif
    {
        [Key]
        public int TarifId { get; set; }

        [Precision(18, 3)]
        public decimal PrixBase { get; set; }

        [Precision(18, 3)]
        public decimal PrixParKm { get; set; }

        [Precision(18, 3)]
        public decimal PrixParMinute { get; set; }

        public int ZoneId { get; set; }

        [ForeignKey("ZoneId")]
        public Zone? Zone { get; set; }
    }
}