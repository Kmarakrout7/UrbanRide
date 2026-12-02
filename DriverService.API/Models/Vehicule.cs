using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DriverService.API.Models
{
    public class Vehicule
    {
        [Key]
        public int VehiculeId { get; set; }

        [Required]
        [StringLength(50)]
        public string Marque { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Modele { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string Matricule { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string Couleur { get; set; } = string.Empty;

        [Range(1, 8)]
        public int NombrePlaces { get; set; }

        [Required]
        public int ConducteurId { get; set; }

        [ForeignKey("ConducteurId")]
        public Conducteur? Conducteur { get; set; }
    }
}