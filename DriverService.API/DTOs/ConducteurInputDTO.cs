using System.ComponentModel.DataAnnotations;

namespace DriverService.API.DTOs
{
    public class ConducteurInputDTO
    {
        [Required]
        public string UtilisateurId { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Nom { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Prenom { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Telephone { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string NumeroPermis { get; set; } = string.Empty;
    }
}