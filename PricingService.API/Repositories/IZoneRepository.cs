using PricingService.API.Models;

namespace PricingService.API.Repositories
{
    public interface IZoneRepository
    {
        Task<(List<Zone> Zones, int Total)>
            GetZonesAsync(int page, int pageSize);

        Task<Zone?> GetZoneByIdAsync(int id);

        Task<Zone> CreateZoneAsync(Zone zone);

        Task UpdateZoneAsync(Zone zone);

        Task DeleteZoneAsync(Zone zone);

        Task<bool> HasTarifAsync(int id);
    }
}