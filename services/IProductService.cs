using helpCoursework.Models;

namespace helpCoursework.Services
{
    /// <summary>
    /// Interface for OurProducts Service - This is the CONTRACT
    /// Any class implementing this interface MUST provide these methods
    /// Demonstrates ABSTRACTION for product management operations
    /// </summary>
    public interface IOurProductService
    {
        /// <summary>
        /// Get all products
        /// </summary>
        Task<List<OurProducts>> GetProductsAsync();

        /// <summary>
        /// Get a single product by its ID
        /// </summary>
        Task<OurProducts?> GetProductByIdAsync(int id);

        /// <summary>
        /// Add a new product
        /// </summary>
        Task<OurProducts> AddProductAsync(OurProducts product);

        /// <summary>
        /// Update an existing product by ID
        /// </summary>
        Task<OurProducts?> UpdateProductAsync(int id, OurProducts product);

        /// <summary>
        /// Delete a product by ID
        /// </summary>
        Task<bool> DeleteProductAsync(int id);
    }
}
