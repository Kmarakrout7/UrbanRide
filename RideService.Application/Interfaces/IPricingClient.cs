using RideService.Application.DTOs;

namespace RideService.Application.Interfaces
{
    public interface IPricingClient
    {
        Task<EstimationDTO?> EstimerPrixAsync(
            int zoneId,
            decimal distanceKm,
            int dureeMinutes,
            CancellationToken cancellationToken = default);
    }
}