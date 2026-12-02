using MediatR;
using RideService.Application.Commands;
using RideService.Application.Exceptions;
using RideService.Application.Interfaces;
using RideService.Domain.Enums;
using UrbanRide.Contracts.Events;

namespace RideService.Application.Handlers.Commands
{
    public class TerminerCourseCommandHandler
        : IRequestHandler<TerminerCourseCommand, Unit>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEventPublisher _eventPublisher;

        public TerminerCourseCommandHandler(
            IUnitOfWork unitOfWork,
            IEventPublisher eventPublisher)
        {
            _unitOfWork = unitOfWork;
            _eventPublisher = eventPublisher;
        }

        public async Task<Unit> Handle(
            TerminerCourseCommand request,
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

            if (course.Statut != StatutCourse.EnCours ||
                !course.ConducteurId.HasValue)
            {
                throw new ConflictException(
                    "La course doit etre en cours.");
            }

            course.Statut = StatutCourse.Terminee;

            course.DateFin = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync(
                cancellationToken);

            await _eventPublisher.PublishAsync(
                new RideCompleted(
                    course.CourseId,
                    course.ConducteurId.Value,
                    course.PrixEstime),
                cancellationToken);

            return Unit.Value;
        }
    }
}