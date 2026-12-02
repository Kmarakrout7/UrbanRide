namespace RideService.Application.DTOs
{
    public class ConducteurDTO
    {
        public int ConducteurId { get; set; }

        public string UtilisateurId { get; set; }
            = string.Empty;

        public string Nom { get; set; }
            = string.Empty;

        public string Prenom { get; set; }
            = string.Empty;

        public bool Disponible { get; set; }
    }
}