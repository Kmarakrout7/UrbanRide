
using Microsoft.EntityFrameworkCore;
using PricingService.API.Models;
using PricingService.API.DTOs;
using PricingService.API.Repositories;

namespace PricingService.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ==========================================
            // 1. Controllers et Swagger
            // ==========================================

            builder.Services.AddControllers();

            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddSwaggerGen();

            // ==========================================
            // 2. Entity Framework Core
            // ==========================================

            builder.Services.AddDbContext<ApplicationContext>(
                options => options.UseSqlServer(
                    builder.Configuration.GetConnectionString("cnx")));

            // ==========================================
            // 3. Repository Pattern
            // ==========================================

            builder.Services.AddScoped<
                IZoneRepository,
                ZoneRepository>();

            builder.Services.AddScoped<
                ITarifRepository,
                TarifRepository>();

            // ==========================================
            // 4. Unit of Work
            // ==========================================

            builder.Services.AddScoped<
                IUnitOfWork,
                UnitOfWork>();

            // ==========================================
            // 5. AutoMapper
            // ==========================================

            builder.Services.AddAutoMapper(
                cfg => { },
                typeof(MappingProfile));

            // ==========================================
            // 6. Construction de l'application
            // ==========================================

            var app = builder.Build();

            // ==========================================
            // 7. Migrations automatiques Docker
            // ==========================================

            if (builder.Configuration.GetValue<bool>(
                "Database:ApplyMigrations"))
            {
                using var scope = app.Services.CreateScope();

                var db = scope.ServiceProvider
                    .GetRequiredService<ApplicationContext>();

                db.Database.Migrate();
            }

            // ==========================================
            // 8. Swagger
            // ==========================================

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();

                app.UseSwaggerUI();
            }
            else
            {
                // HTTPS uniquement hors Docker

                if (!builder.Configuration.GetValue<bool>(
                    "Docker:Enabled"))
                {
                    app.UseHttpsRedirection();
                }
            }

            app.UseAuthorization();

            app.MapControllers();

            // ==========================================
            // 9. Health Check
            // ==========================================

            app.MapGet("/health", () =>
                Results.Ok(new
                {
                    status = "Healthy"
                }));

            // ==========================================
            // 10. Demarrage
            // ==========================================

            app.Run();
        }
    }
}
