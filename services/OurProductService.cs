using helpCoursework.Models;

namespace helpCoursework.Services
{
    /// <summary>
    /// OurProductService - Implementation of IOurProducts
    /// Stores product data in MEMORY (data is lost when app closes)
    /// Demonstrates abstraction, encapsulation, and async operations.
    /// </summary>
    public class OurProductService : IOurProductService
    {
        // Private list acts as an in-memory database
        private readonly List<OurProducts> _products;
        private int _nextId;

        public OurProductService()
        {
            _products = new List<OurProducts>
            {
                new OurProducts
                {
                    Id = 1,
                    ProductName = "Wireless Mouse",
                    Description = "A comfortable and ergonomic wireless mouse.",
                    Price = 25.99m,
                    Quantity = 50,
                    Category = "Electronics",
                    ImageUrl = "https://example.com/images/mouse.jpg"
                },
                new OurProducts
                {
                    Id = 2,
                    ProductName = "Gaming Keyboard",
                    Description = "RGB mechanical keyboard for gaming.",
                    Price = 79.50m,
                    Quantity = 30,
                    Category = "Electronics",
                    ImageUrl = "https://example.com/images/keyboard.jpg"
                },
                new OurProducts
                {
                    Id = 3,
                    ProductName = "Office Chair",
                    Description = "Ergonomic office chair with lumbar support.",
                    Price = 149.00m,
                    Quantity = 20,
                    Category = "Furniture",
                    ImageUrl = "https://example.com/images/chair.jpg"
                }
            };

            _nextId = 4;
        }

        /// <summary>
        /// Retrieve all products
        /// </summary>
        public async Task<List<OurProducts>> GetProductsAsync()
        {
            await Task.Delay(100);
            return _products.ToList();
        }

        /// <summary>
        /// Retrieve a product by ID
        /// </summary>
        public async Task<OurProducts?> GetProductByIdAsync(int id)
        {
            await Task.Delay(50);
            return _products.FirstOrDefault(p => p.Id == id);
        }

        /// <summary>
        /// Add a new product
        /// </summary>
        public async Task<OurProducts> AddProductAsync(OurProducts product)
        {
            await Task.Delay(50);

            product.Id = _nextId++;
            _products.Add(product);

            return product;
        }

        /// <summary>
        /// Update an existing product
        /// </summary>
        public async Task<OurProducts?> UpdateProductAsync(int id, OurProducts product)
        {
            await Task.Delay(50);

            var existingProduct = _products.FirstOrDefault(p => p.Id == id);
            if (existingProduct == null)
                return null;

            existingProduct.ProductName = product.ProductName;
            existingProduct.Description = product.Description;
            existingProduct.Price = product.Price;
            existingProduct.Quantity = product.Quantity;
            existingProduct.Category = product.Category;
            existingProduct.ImageUrl = product.ImageUrl;

            return existingProduct;
        }

        /// <summary>
        /// Delete a product by ID
        /// </summary>
        public async Task<bool> DeleteProductAsync(int id)
        {
            await Task.Delay(50);

            var product = _products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return false;

            _products.Remove(product);
            return true;
        }
    }
}
