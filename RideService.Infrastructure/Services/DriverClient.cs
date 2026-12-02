using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using RideService.Application.DTOs;
using RideService.Application.Exceptions;
using RideService.Application.Interfaces;

namespace RideService.Infrastructure.Services
{
    public class DriverClient : IDriverClient
    {
        private readonly HttpClient _httpClient;

        public DriverClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<ConducteurDTO?>
            GetConducteurAsync(
                int conducteurId,
                CancellationToken cancellationToken = default)
        {
            try
            {
                using var response = await _httpClient
                    .GetAsync(
                        $"api/Conducteur/{conducteurId}",
                        cancellationToken);

                if (response.StatusCode ==
                    HttpStatusCode.NotFound)
                {
                    return null;
                }

                response.EnsureSuccessStatusCode();

                var conducteur = await response.Content
                    .ReadFromJsonAsync<ConducteurDTO>(
                        cancellationToken: cancellationToken);

                if (conducteur == null ||
                    conducteur.ConducteurId != conducteurId)
                {
                    throw new ServiceUnavailableException(
                        "Reponse DriverService invalide.");
                }

                return conducteur;
            }
            catch (HttpRequestException)
            {
                throw new ServiceUnavailableException(
                    "DriverService est indisponible.");
            }
            catch (OperationCanceledException)
                when (!cancellationToken.IsCancellationRequested)
            {
                throw new ServiceUnavailableException(
                    "DriverService ne repond pas.");
            }
            catch (JsonException)
            {
                throw new ServiceUnavailableException(
                    "Reponse DriverService invalide.");
            }
        }
    }
}