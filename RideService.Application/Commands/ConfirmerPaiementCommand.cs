using MediatR;

namespace RideService.Application.Commands
{
    public record ConfirmerPaiementCommand(
        int CourseId,
        int PaiementId,
        decimal Montant)
        : IRequest<Unit>;
}