using Microsoft.EntityFrameworkCore;
using RideService.Application.Exceptions;

namespace RideService.API.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(
            RequestDelegate next,
            ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (OperationCanceledException)
                when (context.RequestAborted.IsCancellationRequested)
            {
                return;
            }
            catch (Exception ex)
            {
                if (context.Response.HasStarted)
                {
                    throw;
                }

                int statusCode = ex switch
                {
                    BadRequestException => 400,

                    NotFoundException => 404,

                    ConflictException => 409,

                    DbUpdateConcurrencyException => 409,

                    ServiceUnavailableException => 503,

                    _ => 500
                };

                if (statusCode >= 500)
                {
                    _logger.LogError(
                        ex,
                        "Erreur dans RideService");
                }

                string message = statusCode == 500
                    ? "Une erreur interne est survenue."
                    : ex is DbUpdateConcurrencyException
                        ? "La course a ete modifiee. Reessayez."
                        : ex.Message;

                context.Response.Clear();

                context.Response.StatusCode = statusCode;

                await context.Response.WriteAsJsonAsync(
                    new
                    {
                        status = statusCode,
                        message = message
                    });
            }
        }
    }
}