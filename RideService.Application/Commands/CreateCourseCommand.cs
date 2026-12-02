using MediatR;
using RideService.Application.DTOs;

namespace RideService.Application.Commands
{
    public record CreateCourseCommand(
        CourseInputDTO Course)
        : IRequest<CourseDTO>;
}