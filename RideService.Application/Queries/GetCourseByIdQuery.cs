using MediatR;
using RideService.Application.DTOs;

namespace RideService.Application.Queries
{
    public record GetCourseByIdQuery(
        int CourseId)
        : IRequest<CourseDTO>;
}