namespace Gateway.API.DTOs
{
    public class AuthResponseDTO
    {
        public string UserId { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Prenom { get; set; } = string.Empty;

        public string Nom { get; set; } = string.Empty;

        public string[] Roles { get; set; } =
            Array.Empty<string>();

        public string Token { get; set; } = string.Empty;

        public DateTime Expiration { get; set; }
    }
}