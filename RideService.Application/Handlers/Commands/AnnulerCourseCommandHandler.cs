using MediatR;
using RideService.Application.Commands;
using RideService.Application.Exceptions;
using RideService.Application.Interfaces;
using RideService.Domain.Enums;
using UrbanRide.Contracts.Events;

namespace RideService.Application.Handlers.Commands
{
    public class AnnulerCourseCommandHandler
        : IRequestHandler<AnnulerCourseCommand, Unit>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEventPublisher _eventPublisher;

        public AnnulerCourseCommandHandler(
            IUnitOfWork unitOfWork,
            IEventPublisher eventPublisher)
        {
            _unitOfWork = unitOfWork;
            _eventPublisher = eventPublisher;
        }

        public async Task<Unit> Handle(
            AnnulerCourseCommand request,
            CancellationToken cancellationToken)
        {
            var course = await _unitOfWork.Courses
                .GetCourseByIdAsync(
                    request.CourseId,
                    cancellationToken);

            if (course == null)
            {
                throw new NotFoundException(
                    "Course introuvable.");
            }

            if (course.Statut != StatutCourse.EnAttente &&
                course.Statut != StatutCourse.Acceptee)
            {
                throw new ConflictException(
                    "Cette course ne peut pas etre annulee.");
            }

            course.Statut = StatutCourse.Annulee;

            await _unitOfWork.SaveChangesAsync(
                cancellationToken);

            await _eventPublisher.PublishAsync(
                new RideCancelled(course.CourseId),
                cancellationToken);

            return Unit.Value;
        }
    }
}