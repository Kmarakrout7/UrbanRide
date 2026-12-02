using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace PaymentService.API.Models
{
    public class Paiement
    {
        [Key]
        public int PaiementId { get; set; }

        public int CourseId { get; set; }

        [Precision(18, 3)]
        public decimal Montant { get; set; }

        public DateTime DatePaiement { get; set; }
            = DateTime.UtcNow;

        [Required]
        [StringLength(30)]
        public string Statut { get; set; }
            = "Effectue";

        [Required]
        [StringLength(30)]
        public string ModePaiement { get; set; }
            = "Simulation";
    }
}