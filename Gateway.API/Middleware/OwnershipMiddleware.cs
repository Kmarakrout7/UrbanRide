
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Gateway.API.Middleware
{
    public class OwnershipMiddleware
    {
        private readonly RequestDelegate _next;
        private static string RideBaseUrl =>
     (Environment.GetEnvironmentVariable("Services__Ride")
     ?? "https://localhost:7103").TrimEnd('/');

        private static string DriverBaseUrl =>
            (Environment.GetEnvironmentVariable("Services__Driver")
             ?? "https://localhost:7101").TrimEnd('/');

        public OwnershipMiddleware(RequestDelegate next)
        {
            _next = next;
        }


        public async Task InvokeAsync(

            HttpContext context,
            IHttpClientFactory factory)
        {
            // Les requetes locales Auth sont traitees avant ce middleware.

            if (context.User.Identity?.IsAuthenticated != true)
            {
                context.Response.StatusCode = 401;
                return;
            }

            var userId = context.User.FindFirst("sub")?.Value;

            if (string.IsNullOrWhiteSpace(userId))
            {
                context.Response.StatusCode = 401;
                return;
            }

            var roles = context.User.FindAll("role")
                .Select(c => c.Value)
                .Distinct()
                .ToArray();

            if (roles.Length != 1)
            {
                context.Response.StatusCode = 403;
                return;
            }

            // Les routes Admin sont controlees par Ocelot.

            if (roles[0] == "Admin")
            {
                await _next(context);
                return;
            }

            var client = factory.CreateClient("OwnershipClient");

            try
            {
                bool allowed = await CanAccessAsync(
                    context, client, userId, roles[0]);

                if (!allowed)
                {
                    context.Response.StatusCode = 403;

                    await context.Response.WriteAsJsonAsync(new
                    {
                        message = "Acces interdit a cette ressource."
                    });

                    return;
                }
            }
            catch (JsonException)
            {
                context.Response.StatusCode = 400;
                return;
            }
            catch (HttpRequestException)
            {
                context.Response.StatusCode = 503;

                await context.Response.WriteAsJsonAsync(new
                {
                    message = "Service de verification indisponible."
                });

                return;
            }
            catch (OperationCanceledException)
                when (!context.RequestAborted.IsCancellationRequested)
            {
                context.Response.StatusCode = 503;
                return;
            }

            await _next(context);
        }

        private static async Task<bool> CanAccessAsync(
            HttpContext context,
            HttpClient client,
            string userId,
            string role)
        {
            var parts = (context.Request.Path.Value ?? "")
                .Split('/', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 2 ||
                !parts[0].Equals("api",
                    StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            string resource = parts[1].ToLowerInvariant();

            bool get = HttpMethods.IsGet(context.Request.Method);
            bool post = HttpMethods.IsPost(context.Request.Method);
            bool patch = HttpMethods.IsPatch(context.Request.Method);

            var ct = context.RequestAborted;

            // PASSAGER

            if (role == "Passager")
            {
                if (get &&
                    (resource == "zone" || resource == "tarif"))
                {
                    return true;
                }

                // Creation d'une course

                if (post && resource == "course" &&
                    parts.Length == 2)
                {
                    return await CheckPassagerBodyAsync(
                        context, userId);
                }

                // Historique du passager

                if (get && resource == "course" &&
                    parts.Length == 4 &&
                    parts[2].Equals("passager",
                        StringComparison.OrdinalIgnoreCase))
                {
                    return string.Equals(
                        parts[3], userId,
                        StringComparison.Ordinal);
                }

                // Consultation ou annulation de sa course

                if (resource == "course" &&
                    parts.Length >= 3 &&
                    int.TryParse(parts[2], out int courseId) &&
                    courseId > 0)
                {
                    bool consultation =
                        get && parts.Length == 3;

                    bool annulation =
                        patch && parts.Length == 4 &&
                        parts[3].Equals("annuler",
                            StringComparison.OrdinalIgnoreCase);

                    if (consultation || annulation)
                    {
                        var course = await GetCourseAsync(
                            client, courseId, ct);

                        return course != null &&
                            course.CourseId == courseId &&
                            course.PassagerId == userId;
                    }
                }

                // Consultation de son paiement

                if (get && resource == "paiement" &&
                    parts.Length == 4 &&
                    parts[2].Equals("course",
                        StringComparison.OrdinalIgnoreCase) &&
                    int.TryParse(parts[3], out int paiementCourseId) &&
                    paiementCourseId > 0)
                {
                    var course = await GetCourseAsync(
                        client, paiementCourseId, ct);

                    return course != null &&
                        course.CourseId == paiementCourseId &&
                        course.PassagerId == userId;
                }
            }

            // CONDUCTEUR

            if (role == "Conducteur")
            {
                // Profil personnel et disponibilite

                if (resource == "conducteur" &&
                    parts.Length >= 3 &&
                    int.TryParse(parts[2], out int conducteurId) &&
                    conducteurId > 0)
                {
                    bool profil = get && parts.Length == 3;

                    bool disponibilite =
                        patch && parts.Length == 4 &&
                        parts[3].Equals("disponibilite",
                            StringComparison.OrdinalIgnoreCase);

                    if (profil || disponibilite)
                    {
                        return await OwnsConducteurAsync(
                            client, conducteurId, userId, ct);
                    }
                }

                // Historique de ses missions

                if (get && resource == "course" &&
                    parts.Length == 4 &&
                    parts[2].Equals("conducteur",
                        StringComparison.OrdinalIgnoreCase) &&
                    int.TryParse(parts[3], out int historiqueId) &&
                    historiqueId > 0)
                {
                    return await OwnsConducteurAsync(
                        client, historiqueId, userId, ct);
                }

                // Consultation, demarrage et terminaison

                if (resource == "course" &&
                    parts.Length >= 3 &&
                    int.TryParse(parts[2], out int courseId) &&
                    courseId > 0)
                {
                    bool consultation =
                        get && parts.Length == 3;

                    bool modification =
                        patch && parts.Length == 4 &&
                        (
                            parts[3].Equals("demarrer",
                                StringComparison.OrdinalIgnoreCase)
                            ||
                            parts[3].Equals("terminer",
                                StringComparison.OrdinalIgnoreCase)
                        );

                    if (consultation || modification)
                    {
                        var course = await GetCourseAsync(
                            client, courseId, ct);

                        if (course == null ||
                            course.CourseId != courseId ||
                            !course.ConducteurId.HasValue)
                        {
                            return false;
                        }

                        return await OwnsConducteurAsync(
                            client,
                            course.ConducteurId.Value,
                            userId,
                            ct);
                    }
                }
            }

            // Tout autre acces est refuse.

            return false;
        }

        private static async Task<bool> CheckPassagerBodyAsync(
            HttpContext context,
            string userId)
        {
            context.Request.EnableBuffering();

            try
            {
                using var document = await JsonDocument.ParseAsync(
                    context.Request.Body,
                    cancellationToken: context.RequestAborted);

                if (document.RootElement.ValueKind !=
                    JsonValueKind.Object)
                {
                    return false;
                }

                var properties = document.RootElement
                    .EnumerateObject()
                    .Where(p => p.Name.Equals(
                        "passagerId",
                        StringComparison.OrdinalIgnoreCase))
                    .ToArray();

                return properties.Length == 1 &&
                    properties[0].Value.ValueKind ==
                        JsonValueKind.String &&
                    properties[0].Value.GetString() == userId;
            }
            finally
            {
                context.Request.Body.Position = 0;
            }
        }

        private static Task<CourseInfo?> GetCourseAsync(
            HttpClient client,
            int courseId,
            CancellationToken ct)
        {
            return GetAsync<CourseInfo>(
                client,
                $"{RideBaseUrl}/api/Course/{courseId}",
                ct);
        }

        private static async Task<bool> OwnsConducteurAsync(
            HttpClient client,
            int conducteurId,
            string userId,
            CancellationToken ct)
        {
            var conducteur = await GetAsync<ConducteurInfo>(
                client,
                $"{DriverBaseUrl}/api/Conducteur/{conducteurId}",
                ct);

            return conducteur != null &&
                conducteur.ConducteurId == conducteurId &&
                conducteur.UtilisateurId == userId;
        }

        private static async Task<T?> GetAsync<T>(
            HttpClient client,
            string url,
            CancellationToken ct)
            where T : class
        {
            using var response = await client.GetAsync(url, ct);

            if (response.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }

            response.EnsureSuccessStatusCode();

            try
            {
                return await response.Content
                    .ReadFromJsonAsync<T>(cancellationToken: ct);
            }
            catch (JsonException ex)
            {
                throw new HttpRequestException(
                    "Reponse du microservice invalide.", ex);
            }
        }

        public record CourseInfo(
            int CourseId,
            string PassagerId,
            int? ConducteurId);

        public record ConducteurInfo(
            int ConducteurId,
            string UtilisateurId);
    }
}
