using Microsoft.EntityFrameworkCore;
using RideService.Application.Interfaces;
using RideService.Domain.Entities;
using RideService.Infrastructure.Persistence;

namespace RideService.Infrastructure.Repositories
{
    public class CourseRepository : ICourseRepository
    {
        private readonly ApplicationContext _context;

        public CourseRepository(
            ApplicationContext context)
        {
            _context = context;
        }

        public async Task<Course?> GetCourseByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            return await _context.Courses.FindAsync(
                new object[] { id },
                cancellationToken);
        }

        public async Task AddCourseAsync(
            Course course,
            CancellationToken cancellationToken = default)
        {
            await _context.Courses.AddAsync(
                course,
                cancellationToken);
        }

        public async Task<(List<Course> Courses, int Total)>
            GetCoursesPassagerAsync(
                string passagerId,
                int page,
                int pageSize,
                CancellationToken cancellationToken = default)
        {
            var query = _context.Courses
                .AsNoTracking()
                .Where(c => c.PassagerId == passagerId);

            var total = await query.CountAsync(
                cancellationToken);

            var courses = await query
                .OrderByDescending(c => c.DateDemande)
                .ThenByDescending(c => c.CourseId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (courses, total);
        }

        public async Task<(List<Course> Courses, int Total)>
            GetCoursesConducteurAsync(
                int conducteurId,
                int page,
                int pageSize,
                CancellationToken cancellationToken = default)
        {
            var query = _context.Courses
                .AsNoTracking()
                .Where(c => c.ConducteurId == conducteurId);

            var total = await query.CountAsync(
                cancellationToken);

            var courses = await query
                .OrderByDescending(c => c.DateDemande)
                .ThenByDescending(c => c.CourseId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (courses, total);
        }
    }
}