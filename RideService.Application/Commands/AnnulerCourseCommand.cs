using MediatR;

namespace RideService.Application.Commands
{
    public record AnnulerCourseCommand(
        int CourseId)
        : IRequest<Unit>;
}