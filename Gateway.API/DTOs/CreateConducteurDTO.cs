
using System.ComponentModel.DataAnnotations;

namespace Gateway.API.DTOs
{
    public class CreateConducteurDTO
    {
        [Required]
        [StringLength(50)]
        public string Nom { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Prenom { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Telephone { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string NumeroPermis { get; set; } = string.Empty;
    }
}
