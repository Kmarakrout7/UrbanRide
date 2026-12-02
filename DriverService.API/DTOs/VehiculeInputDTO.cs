using System.ComponentModel.DataAnnotations;

namespace DriverService.API.DTOs
{
    public class VehiculeInputDTO
    {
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

        [Range(1, int.MaxValue)]
        public int ConducteurId { get; set; }
    }
}