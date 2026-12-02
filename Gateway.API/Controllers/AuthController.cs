
using Gateway.API.Data;
using Gateway.API.DTOs;
using Gateway.API.Models;
using Gateway.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

namespace Gateway.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser>
            _userManager;

        private readonly SignInManager<ApplicationUser>
            _signInManager;

        private readonly ITokenService _tokenService;

        private readonly IdentityContext _context;

        public AuthController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ITokenService tokenService,
            IdentityContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _tokenService = tokenService;
            _context = context;
        }

        // Inscription

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register(
            RegisterDTO dto)
        {
            var existingUser = await _userManager
                .FindByEmailAsync(dto.Email.Trim());

            if (existingUser != null)
            {
                return Conflict(new
                {
                    message = "Cette adresse email existe deja."
                });
            }

            var user = new ApplicationUser
            {
                UserName = dto.Email.Trim(),
                Email = dto.Email.Trim(),
                Prenom = dto.Prenom.Trim(),
                Nom = dto.Nom.Trim()
            };

            // Creation du compte et attribution du role
            // dans une meme transaction

            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            var result = await _userManager.CreateAsync(
                user, dto.Password);

            if (!result.Succeeded)
            {
                await transaction.RollbackAsync();

                return BadRequest(new
                {
                    errors = result.Errors.Select(
                        e => e.Description)
                });
            }

            // Toute inscription publique cree un Passager

            var roleResult = await _userManager
                .AddToRoleAsync(user, "Passager");

            if (!roleResult.Succeeded)
            {
                await transaction.RollbackAsync();

                return StatusCode(500, new
                {
                    message = "Erreur attribution du role."
                });
            }

            await transaction.CommitAsync();

            return StatusCode(201, new
            {
                message = "Compte cree avec succes.",
                userId = user.Id,
                email = user.Email,
                role = "Passager"
            });
        }

        // Connexion

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(
            LoginDTO dto)
        {
            var user = await _userManager
                .FindByEmailAsync(dto.Email.Trim());

            if (user == null)
            {
                return Unauthorized(new
                {
                    message = "Email ou mot de passe incorrect."
                });
            }

            var result = await _signInManager
                .CheckPasswordSignInAsync(
                    user,
                    dto.Password,
                    lockoutOnFailure: true);

            if (!result.Succeeded)
            {
                return Unauthorized(new
                {
                    message = "Connexion refusee."
                });
            }

            var response = await _tokenService
                .GenerateTokenAsync(user);

            return Ok(response);
        }

        // Utilisateur actuellement connecte

        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> Me()
        {
            var userId = User.FindFirst("sub")?.Value;

            if (string.IsNullOrWhiteSpace(userId))
                return Unauthorized();

            var user = await _userManager
                .FindByIdAsync(userId);

            if (user == null)
                return Unauthorized();

            var roles = await _userManager
                .GetRolesAsync(user);

            return Ok(new
            {
                userId = user.Id,
                email = user.Email,
                prenom = user.Prenom,
                nom = user.Nom,
                roles
            });
        }
    }
}
