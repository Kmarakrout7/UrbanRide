using System.ComponentModel.DataAnnotations;

namespace DriverService.API.DTOs
{
    public class DisponibiliteDTO
    {
        [Required]
        public bool? Disponible { get; set; }
    }
}