using RideService.Application.Interfaces;
using RideService.Infrastructure.Persistence;

namespace RideService.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationContext _context;

        public ICourseRepository Courses { get; }

        public UnitOfWork(
            ApplicationContext context,
            ICourseRepository courseRepository)
        {
            _context = context;
            Courses = courseRepository;
        }

        public async Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(
                cancellationToken);
        }
    }
}