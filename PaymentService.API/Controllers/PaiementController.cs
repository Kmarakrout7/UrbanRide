using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PaymentService.API.DTOs;
using PaymentService.API.Repositories;

namespace PaymentService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaiementController : ControllerBase
    {
        private readonly IPaiementRepository _repository;

        private readonly IMapper _mapper;

        public PaiementController(
            IPaiementRepository repository,
            IMapper mapper)
        {
            _repository = repository;

            _mapper = mapper;
        }

        // GET: api/Paiement

        [HttpGet]
        public async Task<IActionResult> GetAll(
            CancellationToken cancellationToken,
            int page = 1,
            int pageSize = 10)
        {
            if (page < 1 ||
                pageSize < 1 ||
                pageSize > 100 ||
                page > int.MaxValue / pageSize)
            {
                return BadRequest(
                    "Pagination invalide.");
            }

            var result = await _repository
                .GetPaiementsAsync(
                    page,
                    pageSize,
                    cancellationToken);

            var paiements =
                _mapper.Map<List<PaiementDTO>>(
                    result.Paiements);

            return Ok(new
            {
                Page = page,

                PageSize = pageSize,

                Total = result.Total,

                TotalPages = (int)Math.Ceiling(
                    (double)result.Total / pageSize),

                Data = paiements
            });
        }

        // GET: api/Paiement/1

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(
            int id,
            CancellationToken cancellationToken)
        {
            var paiement = await _repository
                .GetPaiementByIdAsync(
                    id,
                    cancellationToken);

            if (paiement == null)
            {
                return NotFound(
                    "Paiement introuvable.");
            }

            return Ok(
                _mapper.Map<PaiementDTO>(paiement));
        }

        // GET: api/Paiement/course/1

        [HttpGet("course/{courseId:int}")]
        public async Task<IActionResult> GetByCourseId(
            int courseId,
            CancellationToken cancellationToken)
        {
            var paiement = await _repository
                .GetPaiementByCourseIdAsync(
                    courseId,
                    cancellationToken);

            if (paiement == null)
            {
                return NotFound(
                    "Aucun paiement pour cette course.");
            }

            return Ok(
                _mapper.Map<PaiementDTO>(paiement));
        }
    }
}