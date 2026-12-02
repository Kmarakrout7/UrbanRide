
using Gateway.API.DTOs;
using Gateway.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace Gateway.API.Services
{
    public class TokenService : ITokenService
    {
        private readonly IConfiguration _configuration;

        private readonly UserManager<ApplicationUser>
            _userManager;

        public TokenService(
            IConfiguration configuration,
            UserManager<ApplicationUser> userManager)
        {
            _configuration = configuration;
            _userManager = userManager;
        }

        public async Task<AuthResponseDTO> GenerateTokenAsync(
            ApplicationUser user)
        {
            // Recuperer les roles

            var roles = await _userManager.GetRolesAsync(user);

            // Informations contenues dans le JWT

            var claims = new List<Claim>
            {
                new Claim(
                    JwtRegisteredClaimNames.Sub,
                    user.Id),

                new Claim(
                    JwtRegisteredClaimNames.Email,
                    user.Email ?? string.Empty),

                new Claim(
                    JwtRegisteredClaimNames.Jti,
                    Guid.NewGuid().ToString())
            };

            // Ajouter les roles au JWT

            foreach (var role in roles)
            {
                claims.Add(new Claim("role", role));
            }
            // Lecture des zones et tarifs

            if (roles.Contains("Admin") ||
                roles.Contains("Passager"))
            {
                claims.Add(new Claim("lecturePricing", "true"));
            }

            // Lecture des courses et missions

            if (roles.Contains("Passager") ||
                roles.Contains("Conducteur"))
            {
                claims.Add(new Claim("lectureCourse", "true"));
            }

            // Lecture du profil conducteur

            if (roles.Contains("Admin") ||
                roles.Contains("Conducteur"))
            {
                claims.Add(new Claim("lectureConducteur", "true"));
            }

            // Recuperer la cle secrete

            var jwtKey = _configuration["Jwt:Key"]
                ?? throw new InvalidOperationException(
                    "Cle JWT non configuree.");

            var key = new SymmetricSecurityKey(
                Convert.FromBase64String(jwtKey));

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            // Date d'expiration

            var duration = _configuration.GetValue<int>(
                "Jwt:DurationInMinutes");

            var expiration = DateTime.UtcNow
                .AddMinutes(duration);

            // Generation du token

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: expiration,
                signingCredentials: credentials);

            var tokenString =
                new JwtSecurityTokenHandler()
                    .WriteToken(token);

            return new AuthResponseDTO
            {
                UserId = user.Id,
                Email = user.Email ?? string.Empty,
                Prenom = user.Prenom,
                Nom = user.Nom,
                Roles = roles.ToArray(),
                Token = tokenString,
                Expiration = expiration
            };
        }
    }
}
