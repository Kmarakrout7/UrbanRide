using AutoMapper;
using DriverService.API.DTOs;
using DriverService.API.Models;
using DriverService.API.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace DriverService.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConducteurController : ControllerBase
    {
        private readonly IConducteurRepository _repository;
        private readonly IMapper _mapper;
        private readonly IAffectationRepository
            _affectationRepository;
        public ConducteurController(
            IConducteurRepository repository,
            IMapper mapper,
            IAffectationRepository affectationRepository)
        {
            _repository = repository;

            _mapper = mapper;

            _affectationRepository = affectationRepository;
        }

        // GET: api/Conducteur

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
                .GetConducteursAsync(page, pageSize);

            var conducteurs = _mapper
                .Map<List<ConducteurDTO>>(result.Conducteurs);

            return Ok(new
            {
                Page = page,
                PageSize = pageSize,
                Total = result.Total,
                TotalPages = (int)Math.Ceiling(
                    (double)result.Total / pageSize),
                Data = conducteurs
            });
        }

        // GET: api/Conducteur/1

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var conducteur = await _repository
                .GetConducteurByIdAsync(id);

            if (conducteur == null)
            {
                return NotFound("Conducteur introuvable.");
            }

            return Ok(_mapper.Map<ConducteurDTO>(conducteur));
        }

        [HttpGet("utilisateur/{utilisateurId}")]
        public async Task<IActionResult> GetByUtilisateurId(
            string utilisateurId,
            CancellationToken cancellationToken)
        {
            var conducteurs = await _repository
                .GetByUtilisateurIdAsync(
                    utilisateurId,
                    cancellationToken);

            if (conducteurs.Count == 0)
            {
                return NotFound(new
                {
                    message = "Aucun profil conducteur associe."
                });
            }

            if (conducteurs.Count > 1)
            {
                return Conflict(new
                {
                    message = "Plusieurs profils sont associes a ce compte."
                });
            }

            return Ok(
                _mapper.Map<ConducteurDTO>(conducteurs[0]));
        }


        // POST: api/Conducteur

        [HttpPost]
        public async Task<IActionResult> Create(
            ConducteurInputDTO conducteurDTO)
        {
            var conducteur = _mapper
                .Map<Conducteur>(conducteurDTO);

            conducteur.Disponible = false;

            await _repository
                .CreateConducteurAsync(conducteur);

            var result = _mapper
                .Map<ConducteurDTO>(conducteur);

            return CreatedAtAction(
                nameof(GetById),
                new { id = conducteur.ConducteurId },
                result);
        }

        // PUT: api/Conducteur/1

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id, ConducteurInputDTO conducteurDTO)
        {
            var conducteur = await _repository
                .GetConducteurByIdAsync(id);

            if (conducteur == null)
            {
                return NotFound("Conducteur introuvable.");
            }

            _mapper.Map(conducteurDTO, conducteur);

            await _repository
                .UpdateConducteurAsync(conducteur);

            return NoContent();
        }
        [HttpGet("disponibles")]
        public async Task<IActionResult> GetDisponibles(
    int page = 1, int pageSize = 10)
        {
            if (page < 1 || pageSize < 1 || pageSize > 100
                || page > int.MaxValue / pageSize)
            {
                return BadRequest("Pagination invalide.");
            }

            var result = await _repository
                .GetConducteursDisponiblesAsync(page, pageSize);

            return Ok(new
            {
                Page = page,
                PageSize = pageSize,
                Total = result.Total,
                TotalPages = (int)Math.Ceiling(
                    (double)result.Total / pageSize),
                Data = _mapper.Map<List<ConducteurDTO>>(
                    result.Conducteurs)
            });
        }

        [HttpPatch("{id:int}/disponibilite")]
        public async Task<IActionResult> UpdateDisponibilite(
    int id,
    DisponibiliteDTO dto)
        {
            var conducteur = await _repository
                .GetConducteurByIdAsync(id);

            if (conducteur == null)
            {
                return NotFound(
                    "Conducteur introuvable.");
            }

            if (await _affectationRepository
                .HasAffectationActiveAsync(id))
            {
                return Conflict(
                    "Le conducteur est affecte a une course.");
            }

            if (dto.Disponible == true &&
                !await _repository.HasVehiculesAsync(id))
            {
                return Conflict(
                    "Le conducteur doit posseder un vehicule.");
            }

            conducteur.Disponible = dto.Disponible!.Value;

            await _repository.UpdateConducteurAsync(conducteur);

            return NoContent();
        }

        // DELETE: api/Conducteur/1

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var conducteur = await _repository
                .GetConducteurByIdAsync(id);

            if (conducteur == null)
            {
                return NotFound("Conducteur introuvable.");
            }

            if (await _repository.HasVehiculesAsync(id))
            {
                return Conflict(
                    "Ce conducteur possède des véhicules.");
            }
            if (await _affectationRepository
                .HasAffectationActiveAsync(id))
            {
                return Conflict(
                    "Ce conducteur est affecte a une course.");
            }

            await _repository
                .DeleteConducteurAsync(conducteur);

            return NoContent();

        }
    }
}