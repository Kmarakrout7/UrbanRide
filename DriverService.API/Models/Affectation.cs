namespace DriverService.API.Models
{
    public class Affectation
    {
        public int AffectationId { get; set; }

        public int CourseId { get; set; }

        public int? ConducteurId { get; set; }

        public string Statut { get; set; }
            = "Active";

        public DateTime DateAffectation { get; set; }
            = DateTime.UtcNow;
    }
}