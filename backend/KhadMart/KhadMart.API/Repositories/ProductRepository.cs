using KhadMart.API.Data;
using KhadMart.API.Models;
using Microsoft.EntityFrameworkCore;

namespace KhadMart.API.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly KhadMartDbContext _context;

        public ProductRepository(KhadMartDbContext context)
        {
            _context = context;
        }

        // ✅ CRUD
        public void AddProduct(Product product)
        {
            product.CreatedAt = DateTime.UtcNow;
            product.UpdatedAt = DateTime.UtcNow;
            _context.Products.Add(product);
        }

        public void UpdateProduct(Product product)
        {
            product.UpdatedAt = DateTime.UtcNow;
            _context.Products.Attach(product);
            _context.Entry(product).State = EntityState.Modified;
        }

        public void DeleteProduct(int id)
        {
            var product = _context.Products.Find(id);
            if (product != null)
            {
                _context.Products.Remove(product);
            }
        }

        // ✅ Persistence
        public void SaveChanges()
        {
            _context.SaveChanges();
        }

        // ✅ Retrieval
        public Product? GetProductById(int id)
        {
            return _context.Products.FirstOrDefault(p => p.Id == id);
        }

        public IEnumerable<Product> GetAllProducts()
        {
            return _context.Products.ToList();
        }

        // ✅ Filters
        public IEnumerable<Product> SearchProductsByName(string name)
        {
            return _context.Products
                .Where(p => p.Name.Contains(name, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public IEnumerable<Product> GetProductsByRegion(string region)
        {
            return _context.Products
                .Where(p => p.Region != null && p.Region.Equals(region, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public IEnumerable<Product> GetProductsByCategory(string category)
        {
            if (Enum.TryParse<ProductCategory>(category, true, out var parsedCategory))
            {
                return _context.Products
                    .Where(p => p.Category == parsedCategory)
                    .ToList();
            }
            return new List<Product>();
        }

        // ✅ Async versions (interface-compatible)
        public async Task<Product?> GetProductByIdAsync(int id)
        {
            return await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await _context.Products.ToListAsync();
        }

        public async Task<IEnumerable<Product>> SearchProductsByNameAsync(string name)
        {
            return await _context.Products
                .Where(p => p.Name.Contains(name, StringComparison.OrdinalIgnoreCase))
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetProductsByRegionAsync(string region)
        {
            return await _context.Products
                .Where(p => p.Region != null && p.Region.Equals(region, StringComparison.OrdinalIgnoreCase))
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetProductsByCategoryAsync(string category)
        {
            if (Enum.TryParse<ProductCategory>(category, true, out var parsedCategory))
            {
                return await _context.Products
                    .Where(p => p.Category == parsedCategory)
                    .ToListAsync();
            }
            return new List<Product>();
        }
    }
}