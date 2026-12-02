using System.Data;
using DriverService.API.Models;
using Microsoft.EntityFrameworkCore;

namespace DriverService.API.Repositories
{
    public class AffectationRepository : IAffectationRepository
    {
        private readonly ApplicationContext _context;

        public AffectationRepository(ApplicationContext context)
        {
            _context = context;
        }

        public async Task<Affectation> ReserverAsync(
            int courseId,
            CancellationToken cancellationToken = default)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable,
                    cancellationToken);

            var affectation = await _context.Affectations
                .FirstOrDefaultAsync(
                    a => a.CourseId == courseId,
                    cancellationToken);

            if (affectation != null)
                return affectation;

            var conducteur = await _context.Conducteurs
                .Where(c => c.Disponible &&
                    c.Vehicules.Any() &&
                    !_context.Affectations.Any(a =>
                        a.ConducteurId == c.ConducteurId &&
                        a.Statut == "Active"))
                .OrderBy(c => c.ConducteurId)
                .FirstOrDefaultAsync(cancellationToken);

            affectation = new Affectation
            {
                CourseId = courseId,
                ConducteurId = conducteur?.ConducteurId,
                Statut = conducteur == null
                    ? "Indisponible"
                    : "Active"
            };

            if (conducteur != null)
                conducteur.Disponible = false;

            _context.Affectations.Add(affectation);

            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            return affectation;
        }

        public async Task LibererAsync(
            int courseId,
            bool annulee,
            CancellationToken cancellationToken = default)
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable,
                    cancellationToken);

            var affectation = await _context.Affectations
                .FirstOrDefaultAsync(
                    a => a.CourseId == courseId,
                    cancellationToken);

            if (affectation == null)
            {
                if (!annulee)
                    return;

                _context.Affectations.Add(new Affectation
                {
                    CourseId = courseId,
                    Statut = "Annulee"
                });
            }
            else
            {
                if (affectation.Statut != "Active")
                    return;

                var conducteur = await _context.Conducteurs
                    .FirstOrDefaultAsync(
                        c => c.ConducteurId ==
                            affectation.ConducteurId,
                        cancellationToken);

                if (conducteur != null)
                {
                    conducteur.Disponible =
                        await _context.Vehicules.AnyAsync(
                            v => v.ConducteurId ==
                                conducteur.ConducteurId,
                            cancellationToken);
                }

                affectation.Statut = annulee
                    ? "Annulee"
                    : "Liberee";
            }

            await _context.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }

        public async Task<bool> HasAffectationActiveAsync(
            int conducteurId)
        {
            return await _context.Affectations.AnyAsync(
                a => a.ConducteurId == conducteurId &&
                     a.Statut == "Active");
        }
    }
}