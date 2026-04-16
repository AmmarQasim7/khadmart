using KhadMart.API.Models;

namespace KhadMart.API.Repositories
{
    public interface IFarmerRepository
    {
        // ✅ Sync CRUD
        void AddFarmer(Farmer farmer);
        void UpdateFarmer(Farmer farmer);
        void DeleteFarmer(int id);

        // ✅ Sync Retrieval
        Farmer? GetFarmerById(int id);
        IEnumerable<Farmer> GetAllFarmers();
        IEnumerable<Farmer> GetFarmersByRegion(string region);
        IEnumerable<Farmer> GetFarmersByRole(string role);
        Farmer? GetFarmerByCNIC(string cnic);              // ✅ Added sync CNIC lookup
        bool ExistsByCNIC(string cnic);                    // ✅ Added sync CNIC existence check

        // ✅ Sync Persistence
        void SaveChanges();

        // ✅ Async CRUD
        Task AddFarmerAsync(Farmer farmer);
        Task UpdateFarmerAsync(Farmer farmer);
        Task DeleteFarmerAsync(int id);

        // ✅ Async Retrieval
        Task<Farmer?> GetFarmerByIdAsync(int id);
        Task<IEnumerable<Farmer>> GetAllFarmersAsync();
        Task<IEnumerable<Farmer>> GetFarmersByRegionAsync(string region);
        Task<IEnumerable<Farmer>> GetFarmersByRoleAsync(string role);
        Task<Farmer?> GetFarmerByCNICAsync(string cnic);   // ✅ Added async CNIC lookup
        Task<bool> ExistsByCNICAsync(string cnic);         // ✅ Added async CNIC existence check

        // ✅ Async Persistence
        Task SaveChangesAsync();
    }
}
