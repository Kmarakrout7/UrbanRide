using RideService.Application.DTOs;

namespace RideService.Application.Interfaces
{
    public interface IDriverClient
    {
        Task<ConducteurDTO?> GetConducteurAsync(
            int conducteurId,
            CancellationToken cancellationToken = default);
    }
}