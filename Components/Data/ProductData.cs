using helpCoursework.Models;


namespace helpCoursework.Data
{
    /*
     * Static Product Data Store
     * 
     * Demonstrates: In-memory data storage using static class
     * - Persists data across page navigations
     * - Provides centralized access to product list
     */     
    public static class ProductData
    {
        public static List<Product> ProductsList { get; set; } = new List<Product>
        {
            new Product
            { 
                Id = 1, Name = "Laptop", Image = "https://via.placeholder.com/150", Price = 999.99m, LikesCount = 120,
                Pro = "Electronics", Age = 2, PhoneNumber = "9876543210", Address = "Kathmandu", CreatedDate = DateTime.Now.AddDays(-10)
            },
            new Product
            { 
                Id = 2, Name = "Smartphone", Image = "https://via.placeholder.com/150", Price = 699.99m, LikesCount = 250,
                Pro = "Electronics", Age = 1, PhoneNumber = "9812345678", Address = "Pokhara", CreatedDate = DateTime.Now.AddDays(-20)
            },
            new Product
            { 
                Id = 3, Name = "Headphones", Image = "https://via.placeholder.com/150", Price = 199.99m, LikesCount = 80,
                Pro = "Audio", Age = 1, PhoneNumber = "9801234567", Address = "Lalitpur", CreatedDate = DateTime.Now.AddDays(-5)
            }
        };

        // Next ID for adding new products
        public static int NextProductId { get; set; } = 4;
    }
}
