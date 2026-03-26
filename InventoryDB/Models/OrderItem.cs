using System.ComponentModel.DataAnnotations;

namespace InventoryDB.Models
{
    public class OrderItem
    {
        public int Id { get; set; }

        [Required]
        public int OrderId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Range(1, 999999)]
        public int Quantity { get; set; }

        [Range(0.01, 999999)]
        public decimal UnitPrice { get; set; }

        [Range(0.01, 999999)]
        public decimal SubTotal { get; set; }

        public Order? Order { get; set; }
        public Product? Product { get; set; }
    }
}