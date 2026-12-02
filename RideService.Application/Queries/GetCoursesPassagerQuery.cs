using MediatR;
using RideService.Application.DTOs;

namespace RideService.Application.Queries
{
    public record GetCoursesPassagerQuery(
        string PassagerId,
        int Page,
        int PageSize)
        : IRequest<PagedResultDTO<CourseDTO>>;
}