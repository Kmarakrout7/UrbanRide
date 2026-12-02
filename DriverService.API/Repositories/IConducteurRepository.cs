using DriverService.API.Models;

namespace DriverService.API.Repositories
{
    public interface IConducteurRepository
    {
        Task<(List<Conducteur> Conducteurs, int Total)>
            GetConducteursAsync(int page, int pageSize);

        Task<Conducteur?> GetConducteurByIdAsync(int id);

        Task<Conducteur> CreateConducteurAsync(
            Conducteur conducteur);

        Task UpdateConducteurAsync(Conducteur conducteur);
        Task<List<Conducteur>> GetByUtilisateurIdAsync(
            string utilisateurId,
            CancellationToken cancellationToken = default);

        Task DeleteConducteurAsync(Conducteur conducteur);

        Task<bool> HasVehiculesAsync(int id);
        Task<(List<Conducteur> Conducteurs, int Total)>
    GetConducteursDisponiblesAsync(int page, int pageSize);
    }
}