
using Gateway.API.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Gateway.API.Data
{
    public class IdentityContext
        : IdentityDbContext<ApplicationUser>
    {
        public IdentityContext(
            DbContextOptions<IdentityContext> options)
            : base(options)
        {
        }
    }
}
