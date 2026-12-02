using System.ComponentModel.DataAnnotations;

namespace DriverService.API.Models
{
    public class Conducteur
    {
        [Key]
        public int ConducteurId { get; set; }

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

        public bool Disponible { get; set; } = false;

        public ICollection<Vehicule> Vehicules { get; set; }
            = new List<Vehicule>();
    }
}