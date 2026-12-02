using MediatR;
using RideService.Application.Commands;
using RideService.Application.Interfaces;
using RideService.Domain.Enums;
using UrbanRide.Contracts.Events;

namespace RideService.Application.Handlers.Commands
{
    public class AffecterConducteurCommandHandler
        : IRequestHandler<AffecterConducteurCommand, Unit>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEventPublisher _eventPublisher;

        public AffecterConducteurCommandHandler(
            IUnitOfWork unitOfWork,
            IEventPublisher eventPublisher)
        {
            _unitOfWork = unitOfWork;
            _eventPublisher = eventPublisher;
        }

        public async Task<Unit> Handle(
            AffecterConducteurCommand request,
            CancellationToken cancellationToken)
        {
            var course = await _unitOfWork.Courses
                .GetCourseByIdAsync(
                    request.CourseId,
                    cancellationToken);

            // Compensation si la course a ete annulee.

            if (course == null ||
                course.Statut == StatutCourse.Annulee)
            {
                await _eventPublisher.PublishAsync(
                    new RideCancelled(request.CourseId),
                    cancellationToken);

                return Unit.Value;
            }

            // Ignorer les evenements deja traites.

            if (course.Statut != StatutCourse.EnAttente)
            {
                return Unit.Value;
            }

            course.ConducteurId =
                request.ConducteurId;

            course.Statut = StatutCourse.Acceptee;

            await _unitOfWork.SaveChangesAsync(
                cancellationToken);

            return Unit.Value;
        }
    }
}