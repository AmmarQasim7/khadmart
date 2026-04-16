using KhadMart.API.Data;
using KhadMart.API.Models;
using Microsoft.EntityFrameworkCore;

namespace KhadMart.API.Repositories
{
    public class FarmerRepository : IFarmerRepository
    {
        private readonly KhadMartDbContext _context;

        public FarmerRepository(KhadMartDbContext context)
        {
            _context = context;
        }

        // ✅ Sync Add
        public void AddFarmer(Farmer farmer)
        {
            farmer.CreatedAt = DateTime.UtcNow;
            farmer.UpdatedAt = DateTime.UtcNow;
            _context.Farmers.Add(farmer);
        }

        // ✅ Async Add
        public async Task AddFarmerAsync(Farmer farmer)
        {
            farmer.CreatedAt = DateTime.UtcNow;
            farmer.UpdatedAt = DateTime.UtcNow;
            await _context.Farmers.AddAsync(farmer);
        }

        // ✅ Sync Get by Id
        public Farmer? GetFarmerById(int id)
        {
            return _context.Farmers.FirstOrDefault(f => f.Id == id);
        }

        // ✅ Async Get by Id
        public async Task<Farmer?> GetFarmerByIdAsync(int id)
        {
            return await _context.Farmers.FirstOrDefaultAsync(f => f.Id == id);
        }

        // ✅ Sync Get All
        public IEnumerable<Farmer> GetAllFarmers()
        {
            return _context.Farmers.OrderBy(f => f.Name).ToList();
        }

        // ✅ Async Get All
        public async Task<IEnumerable<Farmer>> GetAllFarmersAsync()
        {
            return await _context.Farmers.OrderBy(f => f.Name).ToListAsync();
        }

        // ✅ Sync Get by Region
        public IEnumerable<Farmer> GetFarmersByRegion(string region)
        {
            return _context.Farmers.Where(f => f.Region == region).ToList();
        }

        // ✅ Async Get by Region
        public async Task<IEnumerable<Farmer>> GetFarmersByRegionAsync(string region)
        {
            return await _context.Farmers.Where(f => f.Region == region).ToListAsync();
        }

        // ✅ Sync Get by Role
        public IEnumerable<Farmer> GetFarmersByRole(string role)
        {
            return _context.Farmers.Where(f => f.Role == role).ToList();
        }

        // ✅ Async Get by Role
        public async Task<IEnumerable<Farmer>> GetFarmersByRoleAsync(string role)
        {
            return await _context.Farmers.Where(f => f.Role == role).ToListAsync();
        }

        // ✅ NEW: Sync Get by CNIC
        public Farmer? GetFarmerByCNIC(string cnic)
        {
            return _context.Farmers.FirstOrDefault(f => f.CNIC == cnic);
        }

        // ✅ NEW: Sync Exists by CNIC
        public bool ExistsByCNIC(string cnic)
        {
            return _context.Farmers.Any(f => f.CNIC == cnic);
        }

        // ✅ NEW: Async Get by CNIC
        public async Task<Farmer?> GetFarmerByCNICAsync(string cnic)
        {
            return await _context.Farmers.FirstOrDefaultAsync(f => f.CNIC == cnic);
        }

        // ✅ NEW: Async Exists by CNIC
        public async Task<bool> ExistsByCNICAsync(string cnic)
        {
            return await _context.Farmers.AnyAsync(f => f.CNIC == cnic);
        }

        // ✅ Sync Update
        public void UpdateFarmer(Farmer farmer)
        {
            farmer.UpdatedAt = DateTime.UtcNow;
            _context.Farmers.Update(farmer);
        }

        // ✅ Async Update
        public async Task UpdateFarmerAsync(Farmer farmer)
        {
            farmer.UpdatedAt = DateTime.UtcNow;
            _context.Farmers.Update(farmer);
            await Task.CompletedTask;
        }

        // ✅ Sync Delete
        public void DeleteFarmer(int id)
        {
            var farmer = _context.Farmers.Find(id);
            if (farmer != null)
            {
                _context.Farmers.Remove(farmer);
            }
        }

        // ✅ Async Delete
        public async Task DeleteFarmerAsync(int id)
        {
            var farmer = await _context.Farmers.FindAsync(id);
            if (farmer != null)
            {
                _context.Farmers.Remove(farmer);
            }
        }

        // ✅ Sync Save
        public void SaveChanges()
        {
            _context.SaveChanges();
        }

        // ✅ Async Save
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
