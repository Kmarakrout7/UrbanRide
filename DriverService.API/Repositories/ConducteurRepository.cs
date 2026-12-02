using DriverService.API.Models;
using Microsoft.EntityFrameworkCore;

namespace DriverService.API.Repositories
{
    public class ConducteurRepository : IConducteurRepository
    {
        private readonly ApplicationContext _context;

        public ConducteurRepository(ApplicationContext context)
        {
            _context = context;
        }

        public async Task<(List<Conducteur> Conducteurs, int Total)>
            GetConducteursAsync(int page, int pageSize)
        {
            var total = await _context.Conducteurs.CountAsync();

            var conducteurs = await _context.Conducteurs
                .AsNoTracking()
                .OrderBy(c => c.ConducteurId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (conducteurs, total);
        }

        public async Task<Conducteur?> GetConducteurByIdAsync(int id)
        {
            return await _context.Conducteurs.FindAsync(id);
        }

        public async Task<Conducteur> CreateConducteurAsync(
            Conducteur conducteur)
        {
            await _context.Conducteurs.AddAsync(conducteur);

            await _context.SaveChangesAsync();

            return conducteur;
        }
        public async Task<(List<Conducteur> Conducteurs, int Total)>
    GetConducteursDisponiblesAsync(int page, int pageSize)
        {
            var query = _context.Conducteurs
                .AsNoTracking()
                .Where(c => c.Disponible == true
                    && c.Vehicules.Any());

            var total = await query.CountAsync();

            var conducteurs = await query
                .OrderBy(c => c.ConducteurId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (conducteurs, total);
        }
        public async Task<List<Conducteur>> GetByUtilisateurIdAsync(
            string utilisateurId,
            CancellationToken cancellationToken = default)
                {
                    return await _context.Conducteurs
                        .AsNoTracking()
                        .Where(c => c.UtilisateurId == utilisateurId)
                        .Take(2)
                        .ToListAsync(cancellationToken);
                }

        public async Task UpdateConducteurAsync(
            Conducteur conducteur)
        {
            _context.Conducteurs.Update(conducteur);

            await _context.SaveChangesAsync();
        }

        public async Task DeleteConducteurAsync(
            Conducteur conducteur)
        {
            _context.Conducteurs.Remove(conducteur);

            await _context.SaveChangesAsync();
        }

        public async Task<bool> HasVehiculesAsync(int id)
        {
            return await _context.Vehicules
                .AnyAsync(v => v.ConducteurId == id);
        }
    }
}