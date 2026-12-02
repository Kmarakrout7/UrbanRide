namespace PaymentService.API.DTOs
{
    public class PaiementDTO
    {
        public int PaiementId { get; set; }

        public int CourseId { get; set; }

        public decimal Montant { get; set; }

        public DateTime DatePaiement { get; set; }

        public string Statut { get; set; }
            = string.Empty;

        public string ModePaiement { get; set; }
            = string.Empty;
    }
}