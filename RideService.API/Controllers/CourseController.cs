using MediatR;
using Microsoft.AspNetCore.Mvc;
using RideService.Application.Commands;
using RideService.Application.DTOs;
using RideService.Application.Queries;

namespace RideService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CourseController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // POST: api/Course

        [HttpPost]
        public async Task<IActionResult> Create(
            CourseInputDTO dto,
            CancellationToken cancellationToken)
        {
            var command = new CreateCourseCommand(dto);

            var course = await _mediator.Send(
                command,
                cancellationToken);

            return CreatedAtAction(
                nameof(GetById),
                new { id = course.CourseId },
                course);
        }

        // GET: api/Course/1

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(
            int id,
            CancellationToken cancellationToken)
        {
            var query = new GetCourseByIdQuery(id);

            var course = await _mediator.Send(
                query,
                cancellationToken);

            return Ok(course);
        }

        // GET: api/Course/passager/passager-001

        [HttpGet("passager/{passagerId}")]
        public async Task<IActionResult>
            GetHistoriquePassager(
                string passagerId,
                CancellationToken cancellationToken,
                int page = 1,
                int pageSize = 10)
        {
            var query = new GetCoursesPassagerQuery(
                passagerId,
                page,
                pageSize);

            var result = await _mediator.Send(
                query,
                cancellationToken);

            return Ok(result);
        }

        // GET: api/Course/conducteur/1

        [HttpGet("conducteur/{conducteurId:int}")]
        public async Task<IActionResult>
            GetHistoriqueConducteur(
                int conducteurId,
                CancellationToken cancellationToken,
                int page = 1,
                int pageSize = 10)
        {
            var query = new GetCoursesConducteurQuery(
                conducteurId,
                page,
                pageSize);

            var result = await _mediator.Send(
                query,
                cancellationToken);

            return Ok(result);
        }

        // PATCH: api/Course/1/demarrer

        [HttpPatch("{id:int}/demarrer")]
        public async Task<IActionResult> Demarrer(
            int id,
            CancellationToken cancellationToken)
        {
            await _mediator.Send(
                new DemarrerCourseCommand(id),
                cancellationToken);

            return NoContent();
        }

        // PATCH: api/Course/1/terminer

        [HttpPatch("{id:int}/terminer")]
        public async Task<IActionResult> Terminer(
            int id,
            CancellationToken cancellationToken)
        {
            await _mediator.Send(
                new TerminerCourseCommand(id),
                cancellationToken);

            return NoContent();
        }

        // PATCH: api/Course/1/annuler

        [HttpPatch("{id:int}/annuler")]
        public async Task<IActionResult> Annuler(
            int id,
            CancellationToken cancellationToken)
        {
            await _mediator.Send(
                new AnnulerCourseCommand(id),
                cancellationToken);

            return NoContent();
        }
    }
}