using Ocelot.DependencyInjection;
using Ocelot.Middleware;

namespace Gateway.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Configuration Ocelot

            builder.Configuration.AddJsonFile(
                "ocelot.json",
                optional: false,
                reloadOnChange: true);

            builder.Services.AddOcelot(
                builder.Configuration);

            var app = builder.Build();

            app.UseHttpsRedirection();

            // Middleware Ocelot

            await app.UseOcelot();

            await app.RunAsync();
        }
    }
}