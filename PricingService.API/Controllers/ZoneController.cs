using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PricingService.API.DTOs;
using PricingService.API.Models;
using PricingService.API.Repositories;

namespace PricingService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ZoneController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ZoneController(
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

            var result = await _unitOfWork.Zones
                .GetZonesAsync(page, pageSize);

            return Ok(new
            {
                Page = page,
                PageSize = pageSize,
                Total = result.Total,
                TotalPages = (int)Math.Ceiling(
                    (double)result.Total / pageSize),
                Data = _mapper.Map<List<ZoneDTO>>(result.Zones)
            });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var zone = await _unitOfWork.Zones
                .GetZoneByIdAsync(id);

            if (zone == null)
                return NotFound("Zone introuvable.");

            return Ok(_mapper.Map<ZoneDTO>(zone));
        }

        [HttpPost]
        public async Task<IActionResult> Create(ZoneInputDTO dto)
        {
            var zone = _mapper.Map<Zone>(dto);

            await _unitOfWork.Zones.CreateZoneAsync(zone);
            await _unitOfWork.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = zone.ZoneId },
                _mapper.Map<ZoneDTO>(zone));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id, ZoneInputDTO dto)
        {
            var zone = await _unitOfWork.Zones
                .GetZoneByIdAsync(id);

            if (zone == null)
                return NotFound("Zone introuvable.");

            _mapper.Map(dto, zone);

            await _unitOfWork.Zones.UpdateZoneAsync(zone);
            await _unitOfWork.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var zone = await _unitOfWork.Zones
                .GetZoneByIdAsync(id);

            if (zone == null)
                return NotFound("Zone introuvable.");

            if (await _unitOfWork.Zones.HasTarifAsync(id))
                return Conflict("Cette zone possede un tarif.");

            await _unitOfWork.Zones.DeleteZoneAsync(zone);
            await _unitOfWork.SaveChangesAsync();

            return NoContent();
        }
    }
}