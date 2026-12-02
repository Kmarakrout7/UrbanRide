using DriverService.API.Models;

namespace DriverService.API.Repositories
{
    public interface IVehiculeRepository
    {
        Task<(List<Vehicule> Vehicules, int Total)>
            GetVehiculesAsync(int page, int pageSize);

        Task<Vehicule?> GetVehiculeByIdAsync(int id);

        Task<Vehicule> CreateVehiculeAsync(
            Vehicule vehicule);

        Task UpdateVehiculeAsync(Vehicule vehicule);

        Task DeleteVehiculeAsync(Vehicule vehicule);

        Task<bool> ConducteurExistsAsync(int conducteurId);

        Task<bool> MatriculeExistsAsync(
            string matricule, int? id = null);
    }
}