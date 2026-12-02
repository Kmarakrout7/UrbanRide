using Microsoft.EntityFrameworkCore;
using PricingService.API.Models;

namespace PricingService.API.Repositories
{
    public class TarifRepository : ITarifRepository
    {
        private readonly ApplicationContext _context;

        public TarifRepository(
            ApplicationContext context)
        {
            _context = context;
        }

        public async Task<(List<Tarif> Tarifs, int Total)>
            GetTarifsAsync(int page, int pageSize)
        {
            var total = await _context.Tarifs
                .CountAsync();

            var tarifs = await _context.Tarifs
                .AsNoTracking()
                .OrderBy(t => t.TarifId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (tarifs, total);
        }

        public async Task<Tarif?>
            GetTarifByIdAsync(int id)
        {
            return await _context.Tarifs.FindAsync(id);
        }

        public async Task<Tarif?> GetTarifByZoneIdAsync(
            int zoneId)
        {
            return await _context.Tarifs
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    t => t.ZoneId == zoneId);
        }

        public async Task<Tarif> CreateTarifAsync(
            Tarif tarif)
        {
            await _context.Tarifs.AddAsync(tarif);

            return tarif;
        }

        public Task UpdateTarifAsync(Tarif tarif)
        {
            _context.Tarifs.Update(tarif);

            return Task.CompletedTask;
        }

        public Task DeleteTarifAsync(Tarif tarif)
        {
            _context.Tarifs.Remove(tarif);

            return Task.CompletedTask;
        }

        public async Task<bool> ZoneExistsAsync(
            int zoneId)
        {
            return await _context.Zones
                .AnyAsync(z => z.ZoneId == zoneId);
        }
    }
}