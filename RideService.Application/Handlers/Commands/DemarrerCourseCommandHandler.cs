using MediatR;
using RideService.Application.Commands;
using RideService.Application.Exceptions;
using RideService.Application.Interfaces;
using RideService.Domain.Enums;

namespace RideService.Application.Handlers.Commands
{
    public class DemarrerCourseCommandHandler
        : IRequestHandler<DemarrerCourseCommand, Unit>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDriverClient _driverClient;

        public DemarrerCourseCommandHandler(
            IUnitOfWork unitOfWork,
            IDriverClient driverClient)
        {
            _unitOfWork = unitOfWork;
            _driverClient = driverClient;
        }

        public async Task<Unit> Handle(
            DemarrerCourseCommand request,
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

            if (course.Statut != StatutCourse.Acceptee ||
                !course.ConducteurId.HasValue)
            {
                throw new ConflictException(
                    "La course doit etre acceptee.");
            }

            var conducteur = await _driverClient
                .GetConducteurAsync(
                    course.ConducteurId.Value,
                    cancellationToken);

            if (conducteur == null)
            {
                throw new ConflictException(
                    "Conducteur introuvable.");
            }

            course.Statut = StatutCourse.EnCours;

            await _unitOfWork.SaveChangesAsync(
                cancellationToken);

            return Unit.Value;
        }
    }
}