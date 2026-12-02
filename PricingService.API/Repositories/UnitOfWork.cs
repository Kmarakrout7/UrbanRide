using PricingService.API.Models;

namespace PricingService.API.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationContext _context;

        public IZoneRepository Zones { get; }

        public ITarifRepository Tarifs { get; }

        public UnitOfWork(
            ApplicationContext context,
            IZoneRepository zoneRepository,
            ITarifRepository tarifRepository)
        {
            _context = context;

            Zones = zoneRepository;

            Tarifs = tarifRepository;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}