using AutoMapper;
using DriverService.API.DTOs;
using DriverService.API.Models;
using DriverService.API.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace DriverService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VehiculeController : ControllerBase
    {
        private readonly IVehiculeRepository _repository;
        private readonly IMapper _mapper;
        private readonly IAffectationRepository
            _affectationRepository;

        public VehiculeController(
            IVehiculeRepository repository,
            IMapper mapper,
            IAffectationRepository affectationRepository)
        {
            _repository = repository;

            _mapper = mapper;

            _affectationRepository = affectationRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            int page = 1, int pageSize = 10)
        {
            if (page < 1 || pageSize < 1 || pageSize > 100
                || page > int.MaxValue / pageSize)
            {
                return BadRequest("Pagination invalide.");
            }

            var result = await _repository
                .GetVehiculesAsync(page, pageSize);

            return Ok(new
            {
                Page = page,
                PageSize = pageSize,
                Total = result.Total,
                TotalPages = (int)Math.Ceiling(
                    (double)result.Total / pageSize),
                Data = _mapper.Map<List<VehiculeDTO>>(
                    result.Vehicules)
            });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var vehicule = await _repository
                .GetVehiculeByIdAsync(id);

            if (vehicule == null)
            {
                return NotFound("Vehicule introuvable.");
            }

            return Ok(_mapper.Map<VehiculeDTO>(vehicule));
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            VehiculeInputDTO dto)
        {
            if (!await _repository
                .ConducteurExistsAsync(dto.ConducteurId))
            {
                return BadRequest("Conducteur inexistant.");
            }

            if (await _repository
                .MatriculeExistsAsync(dto.Matricule))
            {
                return Conflict("Matricule deja utilise.");
            }

            var vehicule = _mapper.Map<Vehicule>(dto);

            await _repository.CreateVehiculeAsync(vehicule);

            return CreatedAtAction(
                nameof(GetById),
                new { id = vehicule.VehiculeId },
                _mapper.Map<VehiculeDTO>(vehicule));
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id, VehiculeInputDTO dto)
        {
            var vehicule = await _repository
                .GetVehiculeByIdAsync(id);

            if (vehicule == null)
            {
                return NotFound("Vehicule introuvable.");
            }

            if (!await _repository
                .ConducteurExistsAsync(dto.ConducteurId))
            {
                return BadRequest("Conducteur inexistant.");
            }
            if (await _affectationRepository
                .HasAffectationActiveAsync(vehicule.ConducteurId)
            || await _affectationRepository
                .HasAffectationActiveAsync(dto.ConducteurId))
            {
                return Conflict(
                    "Un conducteur concerne est affecte a une course.");
            }

            if (await _repository
                .MatriculeExistsAsync(dto.Matricule, id))
            {
                return Conflict("Matricule deja utilise.");
            }

            _mapper.Map(dto, vehicule);

            await _repository.UpdateVehiculeAsync(vehicule);

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var vehicule = await _repository
                .GetVehiculeByIdAsync(id);

            if (vehicule == null)
            {
                return NotFound("Vehicule introuvable.");
            }
            if (await _affectationRepository
                .HasAffectationActiveAsync(
                    vehicule.ConducteurId))
            {
                return Conflict(
                    "Impossible de supprimer le vehicule pendant une course.");
            }

            await _repository.DeleteVehiculeAsync(vehicule);

            return NoContent();
        }
    }
}