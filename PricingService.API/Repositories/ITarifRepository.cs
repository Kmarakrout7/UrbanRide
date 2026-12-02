using PricingService.API.Models;

namespace PricingService.API.Repositories
{
    public interface ITarifRepository
    {
        Task<(List<Tarif> Tarifs, int Total)>
            GetTarifsAsync(int page, int pageSize);

        Task<Tarif?> GetTarifByIdAsync(int id);

        Task<Tarif?> GetTarifByZoneIdAsync(int zoneId);

        Task<Tarif> CreateTarifAsync(Tarif tarif);

        Task UpdateTarifAsync(Tarif tarif);

        Task DeleteTarifAsync(Tarif tarif);

        Task<bool> ZoneExistsAsync(int zoneId);
    }
}