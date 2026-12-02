
using MassTransit;
using Microsoft.EntityFrameworkCore;
using PaymentService.API.Models;
using PaymentService.API.DTOs;
using PaymentService.API.Consumers;
using PaymentService.API.Repositories;

namespace PaymentService.API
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
                IPaiementRepository,
                PaiementRepository>();

            // ==========================================
            // 4. AutoMapper
            // ==========================================

            builder.Services.AddAutoMapper(
                cfg => { },
                typeof(MappingProfile));

            // ==========================================
            // 5. RabbitMQ
            // ==========================================

            builder.Services.AddMassTransit(x =>
            {
                x.AddConsumer<RideCompletedConsumer>();

                x.UsingRabbitMq((context, cfg) =>
                {
                    cfg.Host(
                        builder.Configuration["RabbitMQ:Host"]!,
                        "/",
                        h =>
                        {
                            h.Username(
                                builder.Configuration["RabbitMQ:Username"]!);

                            h.Password(
                                builder.Configuration["RabbitMQ:Password"]!);
                        });

                    cfg.ReceiveEndpoint(
                        "payment-ride-completed",
                        e =>
                        {
                            e.Durable = true;

                            e.AutoDelete = false;

                            e.ConcurrentMessageLimit = 1;

                            e.UseMessageRetry(r =>
                                r.Interval(
                                    3,
                                    TimeSpan.FromSeconds(2)));

                            e.ConfigureConsumer<
                                RideCompletedConsumer>(context);
                        });
                });
            });

            builder.Services.Configure<MassTransitHostOptions>(
                options =>
                {
                    options.WaitUntilStarted = true;

                    options.StartTimeout =
                        TimeSpan.FromSeconds(30);
                });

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

            // ==========================================
            // 9. HTTPS hors Docker
            // ==========================================

            if (!builder.Configuration.GetValue<bool>(
                "Docker:Enabled"))
            {
                app.UseHttpsRedirection();
            }

            app.UseAuthorization();

            app.MapControllers();

            // ==========================================
            // 10. Health Check
            // ==========================================

            app.MapGet("/health", () =>
                Results.Ok(new
                {
                    status = "Healthy"
                }));

            // ==========================================
            // 11. Demarrage
            // ==========================================

            app.Run();
        }
    }
}
