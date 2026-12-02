using AutoMapper;
using MediatR;
using RideService.Application.DTOs;
using RideService.Application.Exceptions;
using RideService.Application.Interfaces;
using RideService.Application.Queries;

namespace RideService.Application.Handlers.Queries
{
    public class GetCoursesConducteurQueryHandler
        : IRequestHandler<GetCoursesConducteurQuery,
            PagedResultDTO<CourseDTO>>
    {
        private readonly ICourseRepository _repository;
        private readonly IMapper _mapper;

        public GetCoursesConducteurQueryHandler(
            ICourseRepository repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<PagedResultDTO<CourseDTO>> Handle(
            GetCoursesConducteurQuery request,
            CancellationToken cancellationToken)
        {
            if (request.ConducteurId <= 0 ||
                request.Page < 1 ||
                request.PageSize < 1 ||
                request.PageSize > 100 ||
                request.Page > int.MaxValue / request.PageSize)
            {
                throw new BadRequestException(
                    "Parametres invalides.");
            }

            var result = await _repository
                .GetCoursesConducteurAsync(
                    request.ConducteurId,
                    request.Page,
                    request.PageSize,
                    cancellationToken);

            return new PagedResultDTO<CourseDTO>
            {
                Page = request.Page,
                PageSize = request.PageSize,
                Total = result.Total,
                Data = _mapper.Map<List<CourseDTO>>(
                    result.Courses)
            };
        }
    }
}