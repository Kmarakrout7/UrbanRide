using Gateway.API.DTOs;
using Gateway.API.Models;

namespace Gateway.API.Services
{
    public interface ITokenService
    {
        Task<AuthResponseDTO> GenerateTokenAsync(
            ApplicationUser user);
    }
}