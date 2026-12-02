using RideService.Domain.Entities;

namespace RideService.Application.Interfaces
{
    public interface ICourseRepository
    {
        Task<Course?> GetCourseByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task AddCourseAsync(
            Course course,
            CancellationToken cancellationToken = default);

        Task<(List<Course> Courses, int Total)>
            GetCoursesPassagerAsync(
                string passagerId,
                int page,
                int pageSize,
                CancellationToken cancellationToken = default);

        Task<(List<Course> Courses, int Total)>
            GetCoursesConducteurAsync(
                int conducteurId,
                int page,
                int pageSize,
                CancellationToken cancellationToken = default);
    }
}