namespace PricingService.API.Repositories
{
    public interface IUnitOfWork
    {
        IZoneRepository Zones { get; }

        ITarifRepository Tarifs { get; }

        Task<int> SaveChangesAsync();
    }
}