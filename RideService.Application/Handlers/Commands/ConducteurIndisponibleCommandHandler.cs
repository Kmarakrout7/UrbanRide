using MediatR;
using RideService.Application.Commands;
using RideService.Application.Interfaces;
using RideService.Domain.Enums;

namespace RideService.Application.Handlers.Commands
{
    public class ConducteurIndisponibleCommandHandler
        : IRequestHandler<
            ConducteurIndisponibleCommand, Unit>
    {
        private readonly IUnitOfWork _unitOfWork;

        public ConducteurIndisponibleCommandHandler(
            IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Unit> Handle(
            ConducteurIndisponibleCommand request,
            CancellationToken cancellationToken)
        {
            var course = await _unitOfWork.Courses
                .GetCourseByIdAsync(
                    request.CourseId,
                    cancellationToken);

            if (course == null ||
                course.Statut != StatutCourse.EnAttente)
            {
                return Unit.Value;
            }

            course.Statut = StatutCourse.Annulee;

            await _unitOfWork.SaveChangesAsync(
                cancellationToken);

            return Unit.Value;
        }
    }
}