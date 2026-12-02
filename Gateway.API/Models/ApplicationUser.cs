
using Microsoft.AspNetCore.Identity;

namespace Gateway.API.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string Prenom { get; set; } = string.Empty;

        public string Nom { get; set; } = string.Empty;
    }
}
