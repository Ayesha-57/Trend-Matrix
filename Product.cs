using System.ComponentModel.DataAnnotations;

namespace MyfirstWebApp.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public decimal Price { get; set; }

        [Required]
        public string ImageUrl { get; set; } = "/images/placeholder.jpg"; // Shein needs bright visuals!

        [Required]
        public string Category { get; set; } = "General";

        [Required]
        public int StockQuantity { get; set; }

        public DateTime DateCreated { get; set; } = DateTime.Now;

        public int Stock { get; set; }
    }
}