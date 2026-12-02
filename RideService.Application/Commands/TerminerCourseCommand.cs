using MediatR;

namespace RideService.Application.Commands
{
    public record TerminerCourseCommand(
        int CourseId)
        : IRequest<Unit>;
}