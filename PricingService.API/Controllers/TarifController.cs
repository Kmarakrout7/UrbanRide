using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PricingService.API.DTOs;
using PricingService.API.Models;
using PricingService.API.Repositories;

namespace PricingService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TarifController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public TarifController(
            IUnitOfWork unitOfWork,
            IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            int page = 1, int pageSize = 10)
        {
            if (page < 1 || pageSize < 1 || pageSize > 100
                || page > int.MaxValue / pageSize)
                return BadRequest("Pagination invalide.");

            var result = await _unitOfWork.Tarifs
                .GetTarifsAsync(page, pageSize);

            return Ok(new
            {
                Page = page,
                PageSize = pageSize,
                Total = result.Total,
                TotalPages = (int)Math.Ceiling(
                    (double)result.Total / pageSize),
                Data = _mapper.Map<List<TarifDTO>>(result.Tarifs)
            });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var tarif = await _unitOfWork.Tarifs
                .GetTarifByIdAsync(id);

            if (tarif == null)
                return NotFound("Tarif introuvable.");

            return Ok(_mapper.Map<TarifDTO>(tarif));
        }

        [HttpPost]
        public async Task<IActionResult> Create(TarifInputDTO dto)
        {
            if (!await _unitOfWork.Tarifs
                .ZoneExistsAsync(dto.ZoneId))
                return BadRequest("Zone inexistante.");

            var existing = await _unitOfWork.Tarifs
                .GetTarifByZoneIdAsync(dto.ZoneId);

            if (existing != null)
                return Conflict("Cette zone possede deja un tarif.");

            var tarif = _mapper.Map<Tarif>(dto);

            await _unitOfWork.Tarifs.CreateTarifAsync(tarif);
            await _unitOfWork.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = tarif.TarifId },
                _mapper.Map<TarifDTO>(tarif));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id, TarifInputDTO dto)
        {
            var tarif = await _unitOfWork.Tarifs
                .GetTarifByIdAsync(id);

            if (tarif == null)
                return NotFound("Tarif introuvable.");

            if (!await _unitOfWork.Tarifs
                .ZoneExistsAsync(dto.ZoneId))
                return BadRequest("Zone inexistante.");

            var existing = await _unitOfWork.Tarifs
                .GetTarifByZoneIdAsync(dto.ZoneId);

            if (existing != null && existing.TarifId != id)
                return Conflict("Cette zone possede deja un tarif.");

            _mapper.Map(dto, tarif);

            await _unitOfWork.Tarifs.UpdateTarifAsync(tarif);
            await _unitOfWork.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var tarif = await _unitOfWork.Tarifs
                .GetTarifByIdAsync(id);

            if (tarif == null)
                return NotFound("Tarif introuvable.");

            await _unitOfWork.Tarifs.DeleteTarifAsync(tarif);
            await _unitOfWork.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("estimation")]
        public async Task<IActionResult> EstimerPrix(
            int zoneId, decimal distanceKm, int dureeMinutes)
        {
            if (zoneId <= 0 ||
                distanceKm < 0.01m ||
                distanceKm > 500 ||
                dureeMinutes <= 0 ||
                dureeMinutes > 1440)
            {
                return BadRequest("Parametres invalides.");
            }

            var tarif = await _unitOfWork.Tarifs
                .GetTarifByZoneIdAsync(zoneId);

            if (tarif == null)
                return NotFound("Aucun tarif pour cette zone.");

            decimal prix = tarif.PrixBase
                + distanceKm * tarif.PrixParKm
                + dureeMinutes * tarif.PrixParMinute;

            return Ok(new EstimationDTO
            {
                ZoneId = zoneId,
                DistanceKm = distanceKm,
                DureeMinutes = dureeMinutes,
                PrixEstime = Math.Round(
                    prix, 3, MidpointRounding.AwayFromZero)
            });
        }
    }
}