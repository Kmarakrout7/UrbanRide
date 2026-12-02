using AutoMapper;
using MediatR;
using RideService.Application.Commands;
using RideService.Application.DTOs;
using RideService.Application.Exceptions;
using RideService.Application.Interfaces;
using RideService.Domain.Entities;
using RideService.Domain.Enums;
using UrbanRide.Contracts.Events;

namespace RideService.Application.Handlers.Commands
{
    public class CreateCourseCommandHandler
        : IRequestHandler<CreateCourseCommand, CourseDTO>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPricingClient _pricingClient;
        private readonly IMapper _mapper;
        private readonly IEventPublisher _eventPublisher;

        public CreateCourseCommandHandler(
            IUnitOfWork unitOfWork,
            IPricingClient pricingClient,
            IMapper mapper,
            IEventPublisher eventPublisher)
        {
            _unitOfWork = unitOfWork;
            _pricingClient = pricingClient;
            _mapper = mapper;
            _eventPublisher = eventPublisher;
        }

        public async Task<CourseDTO> Handle(
            CreateCourseCommand request,
            CancellationToken cancellationToken)
        {
            var dto = request.Course;

            var estimation = await _pricingClient
                .EstimerPrixAsync(
                    dto.ZoneId,
                    dto.DistanceKm,
                    dto.DureeMinutes,
                    cancellationToken);

            if (estimation == null)
            {
                throw new BadRequestException(
                    "Aucun tarif pour cette zone.");
            }

            var course = _mapper.Map<Course>(dto);

            course.PrixEstime = estimation.PrixEstime;
            course.Statut = StatutCourse.EnAttente;
            course.DateDemande = DateTime.UtcNow;
            course.PaiementEffectue = false;

            await _unitOfWork.Courses.AddCourseAsync(
                course,
                cancellationToken);

            await _unitOfWork.SaveChangesAsync(
                cancellationToken);

            // Publication RabbitMQ

            await _eventPublisher.PublishAsync(
                new RideRequested(
                    course.CourseId,
                    course.PassagerId,
                    course.ZoneId),
                cancellationToken);

            return _mapper.Map<CourseDTO>(course);
        }
    }
}