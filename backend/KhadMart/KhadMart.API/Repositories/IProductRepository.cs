using KhadMart.API.Models;

namespace KhadMart.API.Repositories
{
    public interface IProductRepository
    {
        // ✅ CRUD operations
        void AddProduct(Product product);
        void UpdateProduct(Product product);
        void DeleteProduct(int id);

        // ✅ Retrieval
        Product? GetProductById(int id);
        IEnumerable<Product> GetAllProducts();

        // ✅ Search & Filters
        IEnumerable<Product> SearchProductsByName(string name);
        IEnumerable<Product> GetProductsByRegion(string region);
        IEnumerable<Product> GetProductsByCategory(string category);

        // ✅ Persistence
        void SaveChanges();

        // ✅ Async versions (for scalability)
        Task<Product?> GetProductByIdAsync(int id);
        Task<IEnumerable<Product>> GetAllProductsAsync();
        Task<IEnumerable<Product>> SearchProductsByNameAsync(string name);
        Task<IEnumerable<Product>> GetProductsByRegionAsync(string region);
        Task<IEnumerable<Product>> GetProductsByCategoryAsync(string category);
    }
}