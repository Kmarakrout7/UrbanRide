namespace UrbanRide.Contracts.Events
{
    public record RideRequested(
        int CourseId,
        string PassagerId,
        int ZoneId);
}