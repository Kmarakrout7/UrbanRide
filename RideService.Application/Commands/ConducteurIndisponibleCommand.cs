using MediatR;

namespace RideService.Application.Commands
{
    public record ConducteurIndisponibleCommand(
        int CourseId)
        : IRequest<Unit>;
}