namespace helpCoursework.Models
{
    /// <summary>
    /// Product model class - represents a product in our system
    /// </summary>
    public class OurProducts
    {
        public int Id { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string Category { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;

        // Computed property for display
        public string DisplayInfo => $"{ProductName} ({Category}) - ${Price}";
    }
}
