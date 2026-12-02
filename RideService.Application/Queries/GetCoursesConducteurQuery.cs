using MediatR;
using RideService.Application.DTOs;

namespace RideService.Application.Queries
{
    public record GetCoursesConducteurQuery(
        int ConducteurId,
        int Page,
        int PageSize)
        : IRequest<PagedResultDTO<CourseDTO>>;
}