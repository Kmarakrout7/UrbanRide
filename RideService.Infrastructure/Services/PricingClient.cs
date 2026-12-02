
using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using RideService.Application.DTOs;
using RideService.Application.Exceptions;
using RideService.Application.Interfaces;

namespace RideService.Infrastructure.Services
{
    public class PricingClient : IPricingClient
    {
        private readonly HttpClient _httpClient;

        public PricingClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<EstimationDTO?> EstimerPrixAsync(
            int zoneId,
            decimal distanceKm,
            int dureeMinutes,
            CancellationToken cancellationToken = default)
        {
            try
            {
                string distance = distanceKm.ToString(
                    CultureInfo.InvariantCulture);

                string url =
                    $"api/Tarif/estimation?zoneId={zoneId}" +
                    $"&distanceKm={distance}" +
                    $"&dureeMinutes={dureeMinutes}";

                using var response = await _httpClient.GetAsync(
                    url, cancellationToken);

                // Tarif inexistant
                if (response.StatusCode == HttpStatusCode.NotFound)
                {
                    return null;
                }

                // Parametres invalides
                if (response.StatusCode == HttpStatusCode.BadRequest)
                {
                    string error = await response.Content
                        .ReadAsStringAsync(cancellationToken);

                    throw new BadRequestException(
                        $"PricingService : {error}");
                }

                // Afficher les vraies erreurs HTTP
                if (!response.IsSuccessStatusCode)
                {
                    string error = await response.Content
                        .ReadAsStringAsync(cancellationToken);

                    throw new ServiceUnavailableException(
                        $"PricingService a repondu HTTP " +
                        $"{(int)response.StatusCode} " +
                        $"({response.StatusCode}). Detail : {error}");
                }

                var estimation = await response.Content
                    .ReadFromJsonAsync<EstimationDTO>(
                        cancellationToken: cancellationToken);

                if (estimation == null ||
                    estimation.ZoneId != zoneId ||
                    estimation.PrixEstime < 0)
                {
                    throw new ServiceUnavailableException(
                        "Reponse PricingService invalide.");
                }

                return estimation;
            }
            catch (HttpRequestException ex)
            {
                throw new ServiceUnavailableException(
                    $"Impossible de joindre PricingService. " +
                    $"URL : {_httpClient.BaseAddress}. " +
                    $"Detail technique : {ex.Message}");
            }
            catch (OperationCanceledException)
                when (!cancellationToken.IsCancellationRequested)
            {
                throw new ServiceUnavailableException(
                    "PricingService ne repond pas dans le delai imparti.");
            }
            catch (JsonException ex)
            {
                throw new ServiceUnavailableException(
                    $"Reponse JSON invalide de PricingService : {ex.Message}");
            }
        }
    }
}
