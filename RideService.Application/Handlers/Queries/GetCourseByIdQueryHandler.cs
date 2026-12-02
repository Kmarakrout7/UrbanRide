using AutoMapper;
using MediatR;
using RideService.Application.DTOs;
using RideService.Application.Exceptions;
using RideService.Application.Interfaces;
using RideService.Application.Queries;

namespace RideService.Application.Handlers.Queries
{
    public class GetCourseByIdQueryHandler
        : IRequestHandler<GetCourseByIdQuery, CourseDTO>
    {
        private readonly ICourseRepository _repository;
        private readonly IMapper _mapper;

        public GetCourseByIdQueryHandler(
            ICourseRepository repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<CourseDTO> Handle(
            GetCourseByIdQuery request,
            CancellationToken cancellationToken)
        {
            var course = await _repository
                .GetCourseByIdAsync(
                    request.CourseId,
                    cancellationToken);

            if (course == null)
            {
                throw new NotFoundException(
                    "Course introuvable.");
            }

            return _mapper.Map<CourseDTO>(course);
        }
    }
}