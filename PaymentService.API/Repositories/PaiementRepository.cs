using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PaymentService.API.Models;

namespace PaymentService.API.Repositories
{
    public class PaiementRepository
        : IPaiementRepository
    {
        private readonly ApplicationContext _context;

        public PaiementRepository(
            ApplicationContext context)
        {
            _context = context;
        }

        public async Task<(List<Paiement> Paiements, int Total)>
            GetPaiementsAsync(
                int page,
                int pageSize,
                CancellationToken cancellationToken = default)
        {
            var total = await _context.Paiements
                .CountAsync(cancellationToken);

            var paiements = await _context.Paiements
                .AsNoTracking()
                .OrderByDescending(p => p.DatePaiement)
                .ThenByDescending(p => p.PaiementId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return (paiements, total);
        }

        public async Task<Paiement?> GetPaiementByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            return await _context.Paiements
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    p => p.PaiementId == id,
                    cancellationToken);
        }

        public async Task<Paiement?>
            GetPaiementByCourseIdAsync(
                int courseId,
                CancellationToken cancellationToken = default)
        {
            return await _context.Paiements
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    p => p.CourseId == courseId,
                    cancellationToken);
        }

        public async Task<Paiement> CreatePaiementAsync(
            Paiement paiement,
            CancellationToken cancellationToken = default)
        {
            var existing = await GetPaiementByCourseIdAsync(
                paiement.CourseId,
                cancellationToken);

            if (existing != null)
            {
                return existing;
            }

            await _context.Paiements.AddAsync(
                paiement,
                cancellationToken);

            try
            {
                await _context.SaveChangesAsync(
                    cancellationToken);

                return paiement;
            }
            catch (DbUpdateException ex)
                when (ex.InnerException is SqlException sqlEx
                    && (sqlEx.Number == 2601
                        || sqlEx.Number == 2627))
            {
                _context.Entry(paiement).State =
                    EntityState.Detached;

                var existingPaiement =
                    await GetPaiementByCourseIdAsync(
                        paiement.CourseId,
                        cancellationToken);

                if (existingPaiement != null)
                {
                    return existingPaiement;
                }

                throw;
            }
        }
    }
}