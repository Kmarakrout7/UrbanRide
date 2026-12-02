using Microsoft.EntityFrameworkCore;
using PricingService.API.Models;

namespace PricingService.API.Repositories
{
    public class ZoneRepository : IZoneRepository
    {
        private readonly ApplicationContext _context;

        public ZoneRepository(
            ApplicationContext context)
        {
            _context = context;
        }

        public async Task<(List<Zone> Zones, int Total)>
            GetZonesAsync(int page, int pageSize)
        {
            var total = await _context.Zones
                .CountAsync();

            var zones = await _context.Zones
                .AsNoTracking()
                .OrderBy(z => z.ZoneId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (zones, total);
        }

        public async Task<Zone?> GetZoneByIdAsync(int id)
        {
            return await _context.Zones.FindAsync(id);
        }

        public async Task<Zone> CreateZoneAsync(
            Zone zone)
        {
            await _context.Zones.AddAsync(zone);

            return zone;
        }

        public Task UpdateZoneAsync(Zone zone)
        {
            _context.Zones.Update(zone);

            return Task.CompletedTask;
        }

        public Task DeleteZoneAsync(Zone zone)
        {
            _context.Zones.Remove(zone);

            return Task.CompletedTask;
        }

        public async Task<bool> HasTarifAsync(int id)
        {
            return await _context.Tarifs
                .AnyAsync(t => t.ZoneId == id);
        }
    }
}