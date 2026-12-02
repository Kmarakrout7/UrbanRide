using PaymentService.API.Models;

namespace PaymentService.API.Repositories
{
    public interface IPaiementRepository
    {
        Task<(List<Paiement> Paiements, int Total)>
            GetPaiementsAsync(
                int page,
                int pageSize,
                CancellationToken cancellationToken = default);

        Task<Paiement?> GetPaiementByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        Task<Paiement?> GetPaiementByCourseIdAsync(
            int courseId,
            CancellationToken cancellationToken = default);

        Task<Paiement> CreatePaiementAsync(
            Paiement paiement,
            CancellationToken cancellationToken = default);
    }
}