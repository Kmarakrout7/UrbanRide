
using MassTransit;
using Microsoft.EntityFrameworkCore;
using RideService.API.Middleware;
using RideService.Application.Commands;
using RideService.Application.DTOs;
using RideService.Application.Interfaces;
using RideService.Infrastructure.Consumers;
using RideService.Infrastructure.Messaging;
using RideService.Infrastructure.Persistence;
using RideService.Infrastructure.Repositories;
using RideService.Infrastructure.Services;
using RideService.Infrastructure.UnitOfWork;
using System.Text.Json.Serialization;

namespace RideService.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ==========================================
            // 1. Controllers et Swagger
            // ==========================================

            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.Converters
                        .Add(new JsonStringEnumConverter());
                });

            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddSwaggerGen();

            // ==========================================
            // 2. Base de donnees
            // ==========================================

            builder.Services.AddDbContext<ApplicationContext>(
                options => options.UseSqlServer(
                    builder.Configuration.GetConnectionString("cnx")));

            // ==========================================
            // 3. Repository et Unit of Work
            // ==========================================

            builder.Services.AddScoped<
                ICourseRepository,
                CourseRepository>();

            builder.Services.AddScoped<
                IUnitOfWork,
                UnitOfWork>();

            // ==========================================
            // 4. AutoMapper
            // ==========================================

            builder.Services.AddAutoMapper(
                cfg => { },
                typeof(MappingProfile));

            // ==========================================
            // 5. MediatR - CQRS
            // ==========================================

            builder.Services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssemblyContaining<
                    CreateCourseCommand>();
            });

            // ==========================================
            // 6. Communication avec PricingService
            // ==========================================

            builder.Services.AddHttpClient<
                IPricingClient,
                PricingClient>(client =>
                {
                    var baseUrl = builder.Configuration[
                        "Services:PricingService:BaseUrl"];

                    if (string.IsNullOrWhiteSpace(baseUrl))
                    {
                        throw new InvalidOperationException(
                            "URL de PricingService non configuree.");
                    }

                    client.BaseAddress = new Uri(baseUrl);

                    client.Timeout =
                        TimeSpan.FromSeconds(10);
                });

            // ==========================================
            // 7. Communication avec DriverService
            // ==========================================

            builder.Services.AddHttpClient<
                IDriverClient,
                DriverClient>(client =>
                {
                    client.BaseAddress = new Uri(
                        builder.Configuration["Services:Driver"]!);

                    client.Timeout =
                        TimeSpan.FromSeconds(10);
                });

            // ==========================================
            // 8. Publication des evenements
            // ==========================================

            builder.Services.AddScoped<
                IEventPublisher,
                RabbitMqEventPublisher>();

            // ==========================================
            // 9. RabbitMQ
            // ==========================================

            builder.Services.AddMassTransit(x =>
            {
                x.AddConsumer<DriverAssignedConsumer>();

                x.AddConsumer<DriverUnavailableConsumer>();

                x.AddConsumer<PaymentCompletedConsumer>();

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
                        "ride-integration-events",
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
                                DriverAssignedConsumer>(context);

                            e.ConfigureConsumer<
                                DriverUnavailableConsumer>(context);

                            e.ConfigureConsumer<
                                PaymentCompletedConsumer>(context);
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
            // 10. Construction de l'application
            // ==========================================

            var app = builder.Build();

            // ==========================================
            // 11. Migrations automatiques Docker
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
            // 12. Gestion globale des exceptions
            // ==========================================

            app.UseMiddleware<ExceptionMiddleware>();

            // ==========================================
            // 13. Swagger
            // ==========================================

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();

                app.UseSwaggerUI();
            }

            // ==========================================
            // 14. HTTPS hors Docker
            // ==========================================

            if (!builder.Configuration.GetValue<bool>(
                "Docker:Enabled"))
            {
                app.UseHttpsRedirection();
            }

            app.UseAuthorization();

            app.MapControllers();

            // ==========================================
            // 15. Health Check
            // ==========================================

            app.MapGet("/health", () =>
                Results.Ok(new
                {
                    status = "Healthy"
                }));

            // ==========================================
            // 16. Demarrage
            // ==========================================

            app.Run();
        }
    }
}
