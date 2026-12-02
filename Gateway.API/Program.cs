
using Gateway.API.Data;
using Gateway.API.Models;
using Gateway.API.Services;
using Gateway.API.Middleware;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

using Ocelot.DependencyInjection;
using Ocelot.Middleware;

namespace Gateway.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ==========================================
            // 1. Configuration Ocelot
            // ==========================================

            builder.Configuration.AddJsonFile(
                "ocelot.json",
                optional: false,
                reloadOnChange: true);

            // ==========================================
            // 2. Controllers
            // ==========================================

            builder.Services.AddControllers();

            // ==========================================
            // 3. Configuration CORS Angular
            // ==========================================

            builder.Services.AddCors(options =>
            {
                options.AddPolicy(
                    "UrbanRideFrontend",
                    policy =>
                    {
                        policy
                            .WithOrigins("http://localhost:4200")
                            .AllowAnyHeader()
                            .AllowAnyMethod();
                    });
            });

            // ==========================================
            // 4. Base de donnees Identity
            // ==========================================

            builder.Services.AddDbContext<IdentityContext>(
                options =>
                {
                    options.UseSqlServer(
                        builder.Configuration
                            .GetConnectionString("cnx"));
                });

            // ==========================================
            // 5. ASP.NET Core Identity
            // ==========================================

            builder.Services
                .AddIdentityCore<ApplicationUser>(options =>
                {
                    options.User.RequireUniqueEmail = true;

                    options.Password.RequiredLength = 8;

                    options.Password.RequireDigit = true;

                    options.Password.RequireUppercase = true;

                    options.Password.RequireLowercase = true;

                    options.Password.RequireNonAlphanumeric = true;
                })
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<IdentityContext>()
                .AddSignInManager()
                .AddDefaultTokenProviders();

            // ==========================================
            // 6. Recuperation de la cle JWT
            // ==========================================

            var jwtKey = builder.Configuration["Jwt:Key"]
                ?? throw new InvalidOperationException(
                    "Cle secrete JWT non configuree.");

            var signingKey = new SymmetricSecurityKey(
                Convert.FromBase64String(jwtKey));

            // ==========================================
            // 7. Authentication JWT
            // ==========================================

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme =
                    JwtBearerDefaults.AuthenticationScheme;

                options.DefaultChallengeScheme =
                    JwtBearerDefaults.AuthenticationScheme;

                options.DefaultForbidScheme =
                    JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;

                options.TokenValidationParameters =
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,

                        ValidateAudience = true,

                        ValidateLifetime = true,

                        ValidateIssuerSigningKey = true,

                        ValidIssuer =
                            builder.Configuration["Jwt:Issuer"],

                        ValidAudience =
                            builder.Configuration["Jwt:Audience"],

                        IssuerSigningKey = signingKey,

                        ValidAlgorithms = new[]
                        {
                            SecurityAlgorithms.HmacSha256
                        },

                        NameClaimType = "sub",

                        RoleClaimType = "role",

                        ClockSkew = TimeSpan.Zero
                    };
            });

            // ==========================================
            // 8. Authorization
            // ==========================================

            builder.Services.AddAuthorization();

            // ==========================================
            // 9. Services
            // ==========================================

            builder.Services.AddScoped<
                ITokenService,
                TokenService>();

            // ==========================================
            // 10. HttpClient pour verifier la propriete
            // ==========================================

            builder.Services.AddHttpClient(
                "OwnershipClient",
                client =>
                {
                    client.Timeout =
                        TimeSpan.FromSeconds(10);
                });

            // ==========================================
            // 11. Enregistrement Ocelot
            // ==========================================

            builder.Services.AddOcelot(
                builder.Configuration);

            // ==========================================
            // 12. Construction de l'application
            // ==========================================

            var app = builder.Build();

            // ==========================================
            // 13. Migrations automatiques IdentityDb
            // ==========================================

            if (builder.Configuration.GetValue<bool>(
                "Database:ApplyMigrations"))
            {
                using var scope = app.Services.CreateScope();

                var db = scope.ServiceProvider
                    .GetRequiredService<IdentityContext>();

                await db.Database.MigrateAsync();
            }

            // ==========================================
            // 14. Initialisation des roles
            // ==========================================

            await IdentitySeeder.SeedRolesAsync(
                app.Services);

            // ==========================================
            // 15. Initialisation des comptes de test
            // ==========================================

            if (
                app.Environment.IsDevelopment()
                || builder.Configuration.GetValue<bool>(
                    "SeedUsers:Enabled")
            )
            {
                await IdentitySeeder.SeedUsersAsync(
                    app.Services,
                    app.Configuration);
            }
            if (Environment.GetEnvironmentVariable(
        "RESET_DEMO_PASSWORDS") == "true")
            {
                Console.WriteLine(
                    "Reinitialisation terminee.");

                return;
            }

            // ==========================================
            // 16. HTTPS hors Docker
            // ==========================================

            if (!builder.Configuration.GetValue<bool>(
                "Docker:Enabled"))
            {
                app.UseHttpsRedirection();
            }

            // ==========================================
            // 17. Routing
            // ==========================================

            app.UseRouting();

            // ==========================================
            // 18. CORS Angular en developpement
            // ==========================================

            if (app.Environment.IsDevelopment())
            {
                app.UseCors("UrbanRideFrontend");
            }

            // ==========================================
            // 19. Authentication et Authorization
            // ==========================================

            app.UseAuthentication();

            app.UseAuthorization();

            // ==========================================
            // 20. Controllers locaux et Health Check
            // ==========================================

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();

                endpoints.MapGet("/health", () =>
                    Results.Ok(new
                    {
                        status = "Healthy"
                    }))
                    .AllowAnonymous();
            });

            // ==========================================
            // 21. Pipeline personnalise Ocelot
            // ==========================================

            var pipeline = new OcelotPipelineConfiguration
            {
                PreErrorResponderMiddleware =
                    async (context, next) =>
                    {
                        // Validation explicite du JWT

                        var authenticationResult =
                            await context.AuthenticateAsync(
                                JwtBearerDefaults
                                    .AuthenticationScheme);

                        if (
                            !authenticationResult.Succeeded
                            || authenticationResult.Principal == null
                        )
                        {
                            await context.ChallengeAsync(
                                JwtBearerDefaults
                                    .AuthenticationScheme);

                            return;
                        }

                        context.User =
                            authenticationResult.Principal;

                        // Recuperation de HttpClientFactory

                        var factory = context.RequestServices
                            .GetRequiredService<IHttpClientFactory>();

                        // Verification de la propriete

                        var ownershipMiddleware =
                            new OwnershipMiddleware(
                                _ => next());

                        await ownershipMiddleware.InvokeAsync(
                            context,
                            factory);
                    }
            };

            // ==========================================
            // 22. Demarrage Ocelot
            // ==========================================

            await app.UseOcelot(pipeline);

            // ==========================================
            // 23. Execution de l'application
            // ==========================================

            await app.RunAsync();
        }
    }
}
