using DriverService.API.Models;
using Microsoft.EntityFrameworkCore;

namespace DriverService.API.Repositories
{
    public class VehiculeRepository : IVehiculeRepository
    {
        private readonly ApplicationContext _context;

        public VehiculeRepository(ApplicationContext context)
        {
            _context = context;
        }

        public async Task<(List<Vehicule> Vehicules, int Total)>
            GetVehiculesAsync(int page, int pageSize)
        {
            var total = await _context.Vehicules.CountAsync();

            var vehicules = await _context.Vehicules
                .AsNoTracking()
                .OrderBy(v => v.VehiculeId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (vehicules, total);
        }

        public async Task<Vehicule?> GetVehiculeByIdAsync(int id)
        {
            return await _context.Vehicules.FindAsync(id);
        }

        public async Task<Vehicule> CreateVehiculeAsync(
            Vehicule vehicule)
        {
            await _context.Vehicules.AddAsync(vehicule);
            await _context.SaveChangesAsync();

            return vehicule;
        }

        public async Task UpdateVehiculeAsync(Vehicule vehicule)
        {
            _context.Vehicules.Update(vehicule);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteVehiculeAsync(Vehicule vehicule)
        {
            _context.Vehicules.Remove(vehicule);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ConducteurExistsAsync(
            int conducteurId)
        {
            return await _context.Conducteurs
                .AnyAsync(c => c.ConducteurId == conducteurId);
        }

        public async Task<bool> MatriculeExistsAsync(
            string matricule, int? id = null)
        {
            return await _context.Vehicules.AnyAsync(v =>
                v.Matricule == matricule &&
                (!id.HasValue || v.VehiculeId != id.Value));
        }
    }
}