using DriverService.API.Models;

namespace DriverService.API.Repositories
{
    public interface IAffectationRepository
    {
        Task<Affectation> ReserverAsync(
            int courseId,
            CancellationToken cancellationToken = default);

        Task LibererAsync(
            int courseId,
            bool annulee,
            CancellationToken cancellationToken = default);

        Task<bool> HasAffectationActiveAsync(
            int conducteurId);
    }
}