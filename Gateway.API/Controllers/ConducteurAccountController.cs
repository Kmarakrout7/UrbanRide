
using System.Net;
using System.Net.Http.Json;
using Gateway.API.Data;
using Gateway.API.DTOs;
using Gateway.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Gateway.API.Controllers
{
    [ApiController]
    [Route("api/Auth")]
    [Authorize(Roles = "Admin")]
    public class ConducteurAccountController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IdentityContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;

        public ConducteurAccountController(
            UserManager<ApplicationUser> userManager,
            IdentityContext context,
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _context = context;
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
        }

        [HttpPost("creer-conducteur")]
        public async Task<IActionResult> CreateConducteur(
            CreateConducteurDTO dto)
        {
            // 1. Verification de l'adresse email

            var email = dto.Email.Trim();

            var existingUser =
                await _userManager.FindByEmailAsync(email);

            if (existingUser != null)
            {
                return Conflict(new
                {
                    message = "Cette adresse email existe deja."
                });
            }

            // 2. Preparation du compte Identity

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                Nom = dto.Nom.Trim(),
                Prenom = dto.Prenom.Trim(),

                // Compte bloque pendant la creation du profil
                LockoutEnabled = true,
                LockoutEnd = DateTimeOffset.UtcNow.AddYears(100)
            };

            // 3. Creation du compte et attribution du role

            await using (var transaction =
                await _context.Database.BeginTransactionAsync())
            {
                var creationResult =
                    await _userManager.CreateAsync(
                        user, dto.Password);

                if (!creationResult.Succeeded)
                {
                    await transaction.RollbackAsync();

                    return BadRequest(new
                    {
                        message = "Creation du compte impossible.",
                        errors = creationResult.Errors
                            .Select(e => e.Description)
                    });
                }

                var roleResult =
                    await _userManager.AddToRoleAsync(
                        user, "Conducteur");

                if (!roleResult.Succeeded)
                {
                    await transaction.RollbackAsync();

                    return StatusCode(500, new
                    {
                        message = "Erreur attribution du role."
                    });
                }

                await transaction.CommitAsync();
            }

            // 4. Preparation du profil conducteur

            var conducteur = new
            {
                utilisateurId = user.Id,
                nom = dto.Nom.Trim(),
                prenom = dto.Prenom.Trim(),
                telephone = dto.Telephone.Trim(),
                numeroPermis = dto.NumeroPermis.Trim()
            };

            // 5. Communication avec DriverService

            var driverUrl =
                (_configuration["Services:Driver"]
                    ?? "https://localhost:7101")
                .TrimEnd('/');

            var client = _httpClientFactory
                .CreateClient("OwnershipClient");

            HttpResponseMessage response;

            try
            {
                response = await client.PostAsJsonAsync(
                    $"{driverUrl}/api/Conducteur",
                    conducteur);
            }
            catch (HttpRequestException)
            {
                return StatusCode(503, new
                {
                    message = "DriverService indisponible. " +
                              "Le compte reste bloque en attente " +
                              "de verification."
                });
            }
            catch (TaskCanceledException)
            {
                return StatusCode(504, new
                {
                    message = "Delai de communication depasse. " +
                              "Le compte reste bloque en attente " +
                              "de verification."
                });
            }

            using (response)
            {
                // 6. Gestion des erreurs DriverService

                if (!response.IsSuccessStatusCode)
                {
                    if (response.StatusCode == HttpStatusCode.BadRequest
                        || response.StatusCode == HttpStatusCode.Conflict)
                    {
                        var deleteResult =
                            await _userManager.DeleteAsync(user);

                        if (deleteResult.Succeeded)
                        {
                            return StatusCode(
                                (int)response.StatusCode,
                                new
                                {
                                    message =
                                        "Creation du profil refusee. " +
                                        "Compte Identity annule."
                                });
                        }
                    }

                    return StatusCode(502, new
                    {
                        message = "Creation du profil non confirmee. " +
                                  "Le compte reste bloque."
                    });
                }
            }

            // 7. Activation du compte

            var activationResult =
                await _userManager.SetLockoutEndDateAsync(
                    user, null);

            if (!activationResult.Succeeded)
            {
                return StatusCode(500, new
                {
                    message = "Profil cree mais activation " +
                              "du compte impossible."
                });
            }

            // 8. Retour du resultat

            return StatusCode(201, new
            {
                message = "Conducteur cree avec succes.",
                utilisateurId = user.Id,
                email = user.Email,
                nom = user.Nom,
                prenom = user.Prenom,
                role = "Conducteur"
            });
        }
    }
}
