
using Gateway.API.Models;
using Microsoft.AspNetCore.Identity;

namespace Gateway.API.Data
{
    public static class IdentitySeeder
    {
        public static async Task SeedRolesAsync(
            IServiceProvider services)
        {
            using var scope = services.CreateScope();

            var roleManager = scope.ServiceProvider
                .GetRequiredService<RoleManager<IdentityRole>>();

            string[] roles =
            {
                "Admin",
                "Conducteur",
                "Passager"
            };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    var result = await roleManager.CreateAsync(
                        new IdentityRole(role));

                    if (!result.Succeeded)
                    {
                        throw new InvalidOperationException(
                            $"Impossible de creer le role {role}.");
                    }
                }
            }
        }

        public static async Task SeedUsersAsync(
            IServiceProvider services,
            IConfiguration configuration)
        {
            using var scope = services.CreateScope();

            var userManager = scope.ServiceProvider
                .GetRequiredService<UserManager<ApplicationUser>>();

            var adminPassword =
                configuration["SeedUsers:AdminPassword"]
                ?? throw new InvalidOperationException(
                    "Mot de passe Admin non configure.");

            var conducteurPassword =
                configuration["SeedUsers:ConducteurPassword"]
                ?? throw new InvalidOperationException(
                    "Mot de passe Conducteur non configure.");

            await CreateUserAsync(
                userManager,
                "admin@urbanride.test",
                adminPassword,
                "Admin",
                "UrbanRide",
                "Admin");

            await CreateUserAsync(
                userManager,
                "conducteur@urbanride.test",
                conducteurPassword,
                "Mohamed",
                "Test",
                "Conducteur");
        }

        private static async Task CreateUserAsync(
            UserManager<ApplicationUser> userManager,
            string email,
            string password,
            string prenom,
            string nom,
            string role)
        {
            var user = await userManager.FindByEmailAsync(email);

            // Cas d'un utilisateur deja existant
            if (user != null)
            {
                var existingRoles =
                    await userManager.GetRolesAsync(user);

                if (existingRoles.Count != 1 ||
                    !existingRoles.Contains(role))
                {
                    throw new InvalidOperationException(
                        $"Le compte {email} existe avec un role different.");
                }

                // Reinitialisation temporaire des mots de passe
                // uniquement lorsque cette option est activee.
               

                return;
            }

            // Creation d'un nouvel utilisateur
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                Prenom = prenom,
                Nom = nom
            };

            var result = await userManager.CreateAsync(
                user, password);

            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join(", ",
                        result.Errors.Select(e => e.Description)));
            }

            // Attribution du role
            var roleResult = await userManager.AddToRoleAsync(
                user, role);

            if (!roleResult.Succeeded)
            {
                await userManager.DeleteAsync(user);

                throw new InvalidOperationException(
                    $"Impossible d'attribuer le role {role}.");
            }
        }
    }
}
