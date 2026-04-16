using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using KhadMart.API.Models;
using KhadMart.API.Repositories;

namespace KhadMart.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductRepository _productRepo;

        public ProductController(IProductRepository productRepo)
        {
            _productRepo = productRepo;
        }

        /// <summary>
        /// Adds a new product to the catalog.
        /// </summary>
        /// <param name="dto">Product details including Name, Category, Region, Price, Stock, and SubsidyRate.</param>
        /// <returns>
        /// 200 OK: Product added successfully.  
        /// 400 BadRequest: Invalid product details.  
        /// 500 InternalServerError: Error while adding product.
        /// </returns>
        [Authorize(Roles = "Admin")]
        [HttpPost("add")]
        public async Task<IActionResult> AddProduct([FromBody] ProductCreateDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.Name) || dto.Price <= 0)
                return BadRequest("Invalid product details");

            var product = new Product
            {
                Name = dto.Name,
                Category = Enum.TryParse<ProductCategory>(dto.Category, true, out var parsedCategory)
                    ? parsedCategory
                    : ProductCategory.Seeds,
                Region = dto.Region,
                Price = dto.Price,
                Stock = dto.Stock,
                SubsidyRate = dto.SubsidyRate ?? 0,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            try
            {
                _productRepo.AddProduct(product);
                _productRepo.SaveChanges();
                return Ok(new { message = "Product added successfully", product });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error adding product: {ex.Message}");
            }
        }

        /// <summary>
        /// Updates an existing product by ID.
        /// </summary>
        /// <param name="id">The product ID to update.</param>
        /// <param name="dto">Updated product details including Name, Category, Region, Price, Stock, and SubsidyRate.</param>
        /// <returns>
        /// 200 OK: Product updated successfully.  
        /// 404 NotFound: Product not found.  
        /// 500 InternalServerError: Error while updating product.
        /// </returns>
        [Authorize(Roles = "Admin")]
        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] ProductUpdateDto dto)
        {
            var existing = await _productRepo.GetProductByIdAsync(id);
            if (existing == null)
                return NotFound("Product not found");

            existing.Name = dto.Name ?? existing.Name;
            existing.Region = dto.Region ?? existing.Region;
            existing.Stock = dto.Stock ?? existing.Stock;
            existing.SubsidyRate = dto.SubsidyRate ?? existing.SubsidyRate;
            existing.Price = dto.Price ?? existing.Price;

            if (!string.IsNullOrEmpty(dto.Category))
            {
                if (Enum.TryParse<ProductCategory>(dto.Category, true, out var parsedCategory))
                {
                    existing.Category = parsedCategory;
                }
            }

            existing.UpdatedAt = DateTime.UtcNow;

            try
            {
                _productRepo.UpdateProduct(existing);
                _productRepo.SaveChanges();
                return Ok(new { message = "Product updated successfully", existing });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error updating product: {ex.Message}");
            }
        }

        /// <summary>
        /// Deletes a product by ID.
        /// </summary>
        /// <param name="id">The product ID to delete.</param>
        /// <returns>
        /// 200 OK: Product deleted successfully.  
        /// 404 NotFound: Product not found.  
        /// 500 InternalServerError: Error while deleting product.
        /// </returns>
        [Authorize(Roles = "Admin")]
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var existing = await _productRepo.GetProductByIdAsync(id);
            if (existing == null)
                return NotFound("Product not found");

            try
            {
                _productRepo.DeleteProduct(id);
                _productRepo.SaveChanges();
                return Ok(new { message = "Product deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error deleting product: {ex.Message}");
            }
        }

        /// <summary>
        /// Retrieves all products available in the catalog.
        /// </summary>
        /// <returns>
        /// 200 OK: List of products.  
        /// 404 NotFound: No products available.
        /// </returns>
        [Authorize(Roles = "Farmer")]
        [HttpGet("list")]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _productRepo.GetAllProductsAsync();
            if (products == null || !products.Any())
                return NotFound("No products available");

            return Ok(products);
        }

        /// <summary>
        /// Searches products by name.
        /// </summary>
        /// <param name="name">The product name or keyword to search.</param>
        /// <returns>
        /// 200 OK: Matching products.  
        /// 400 BadRequest: Search term is empty.  
        /// 404 NotFound: No products found.
        /// </returns>
        [Authorize(Roles = "Farmer")]
        [HttpGet("search")]
        public async Task<IActionResult> SearchProductsByName([FromQuery] string name)
        {
            if (string.IsNullOrEmpty(name))
                return BadRequest("Search term cannot be empty");

            var products = await _productRepo.SearchProductsByNameAsync(name);
            if (products == null || !products.Any())
                return NotFound($"No products found with name containing '{name}'");

            return Ok(products);
        }

        /// <summary>
        /// Retrieves products filtered by region.
        /// </summary>
        /// <param name="region">Region name to filter products.</param>
        /// <returns>
        /// 200 OK: Products found in the region.  
        /// 404 NotFound: No products found in the region.
        /// </returns>
        [Authorize(Roles = "Farmer")]
        [HttpGet("region/{region}")]
        public async Task<IActionResult> GetProductsByRegion(string region)
        {
            var products = await _productRepo.GetProductsByRegionAsync(region);
            if (products == null || !products.Any())
                return NotFound($"No products found in region '{region}'");

            return Ok(products);
        }

        /// <summary>
        /// Retrieves products filtered by category.
        /// </summary>
        /// <param name="category">Category name to filter products.</param>
        /// <returns>
        /// 200 OK: Products found in the category.  
        /// 404 NotFound: No products found in the category.
        /// </returns>
        [Authorize(Roles = "Farmer")]
        [HttpGet("category/{category}")]
        public async Task<IActionResult> GetProductsByCategory(string category)
        {
            var products = await _productRepo.GetProductsByCategoryAsync(category);
            if (products == null || !products.Any())
                return NotFound($"No products found in category '{category}'");

            return Ok(products);
        }
    }
}