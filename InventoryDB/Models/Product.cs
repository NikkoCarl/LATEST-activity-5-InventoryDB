using System.ComponentModel.DataAnnotations;

namespace InventoryDB.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        public string ProductCode { get; set; } = "";

        [Required]
        public string? Name { get; set; }

        [Range(0.01, 999999)]
        public decimal Price { get; set; }

        [Range(0, 999999)]
        public int Stock { get; set; }
    }
}