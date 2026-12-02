using MediatR;
using RideService.Application.Commands;
using RideService.Application.Interfaces;
using RideService.Domain.Enums;

namespace RideService.Application.Handlers.Commands
{
    public class ConfirmerPaiementCommandHandler
        : IRequestHandler<ConfirmerPaiementCommand, Unit>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ConfirmerPaiementCommandHandler(
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Unit> Handle(
            ConfirmerPaiementCommand request,
            CancellationToken cancellationToken)
        {
            var course = await _unitOfWork.Courses
                .GetCourseByIdAsync(
                    request.CourseId,
                    cancellationToken);

            if (course == null ||
                course.Statut != StatutCourse.Terminee)
            {
                return Unit.Value;
            }

            if (course.PaiementEffectue)
            {
                return Unit.Value;
            }

            if (course.PrixEstime != request.Montant)
            {
                throw new InvalidOperationException(
                    "Montant du paiement incorrect.");
            }

            course.PaiementEffectue = true;

            await _unitOfWork.SaveChangesAsync(
                cancellationToken);

            return Unit.Value;
        }
    }
}