
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Text.Json;

namespace Gateway.API.Controllers
{
    [ApiController]
    [Route("api/Auth/conducteur")]
    [Authorize(Roles = "Conducteur")]
    public class MonConducteurController : ControllerBase
    {
        private readonly IHttpClientFactory _factory;

        private readonly IConfiguration _configuration;

        public MonConducteurController(
            IHttpClientFactory factory,
            IConfiguration configuration)
        {
            _factory = factory;
            _configuration = configuration;
        }

        [HttpGet]
        public async Task<IActionResult> Get(
            CancellationToken cancellationToken)
        {
            // Identifiant issu du JWT valide

            var userId = User.FindFirst("sub")?.Value;

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized();
            }

            var baseUrl =
                _configuration["Services:Driver"]
                ?? "https://localhost:7101";

            var url = baseUrl.TrimEnd('/')
                + "/api/Conducteur/utilisateur/"
                + Uri.EscapeDataString(userId);

            var client =
                _factory.CreateClient("OwnershipClient");

            try
            {
                using var response = await client.GetAsync(
                    url,
                    cancellationToken);

                if (response.StatusCode ==
                    HttpStatusCode.NotFound)
                {
                    return NotFound(new
                    {
                        message =
                            "Aucun profil conducteur associe a votre compte."
                    });
                }

                if (response.StatusCode ==
                    HttpStatusCode.Conflict)
                {
                    return Conflict(new
                    {
                        message =
                            "Association conducteur en double."
                    });
                }

                if (!response.IsSuccessStatusCode)
                {
                    return StatusCode(503, new
                    {
                        message = "DriverService indisponible."
                    });
                }

                var body = await response.Content
                    .ReadAsStringAsync(cancellationToken);

                using var document =
                    JsonDocument.Parse(body);

                if (!document.RootElement.TryGetProperty(
                        "utilisateurId",
                        out var property)
                    || property.ValueKind !=
                        JsonValueKind.String
                    || property.GetString() != userId)
                {
                    return Forbid();
                }

                return Content(body, "application/json");
            }
            catch (HttpRequestException)
            {
                return StatusCode(503, new
                {
                    message = "DriverService inaccessible."
                });
            }
            catch (JsonException)
            {
                return StatusCode(502, new
                {
                    message = "Reponse DriverService invalide."
                });
            }
            catch (OperationCanceledException)
                when (!cancellationToken.IsCancellationRequested)
            {
                return StatusCode(503, new
                {
                    message = "Delai de reponse depasse."
                });
            }
        }
    }
}
