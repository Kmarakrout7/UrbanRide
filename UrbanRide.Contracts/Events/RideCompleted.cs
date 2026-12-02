namespace UrbanRide.Contracts.Events
{
    public record RideCompleted(
        int CourseId,
        int ConducteurId,
        decimal Montant);
}