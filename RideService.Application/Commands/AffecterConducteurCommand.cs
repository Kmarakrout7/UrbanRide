using MediatR;

namespace RideService.Application.Commands
{
    public record AffecterConducteurCommand(
        int CourseId,
        int ConducteurId)
        : IRequest<Unit>;
}