namespace RideService.Application.Interfaces
{
    public interface IUnitOfWork
    {
        ICourseRepository Courses { get; }

        Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default);
    }
}