namespace UrbanRide.Contracts.Events
{
    public record PaymentCompleted(
        int CourseId,
        int PaiementId,
        decimal Montant);
}