using MediatR;

namespace RideService.Application.Commands
{
    public record DemarrerCourseCommand(
        int CourseId)
        : IRequest<Unit>;
}