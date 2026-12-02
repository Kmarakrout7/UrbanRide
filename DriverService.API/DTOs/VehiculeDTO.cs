namespace DriverService.API.DTOs
{
    public class VehiculeDTO
    {
        public int VehiculeId { get; set; }

        public string Marque { get; set; } = string.Empty;

        public string Modele { get; set; } = string.Empty;

        public string Matricule { get; set; } = string.Empty;

        public string Couleur { get; set; } = string.Empty;

        public int NombrePlaces { get; set; }

        public int ConducteurId { get; set; }
    }
}