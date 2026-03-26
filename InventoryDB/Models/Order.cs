using System.ComponentModel.DataAnnotations;

namespace InventoryDB.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [Range(0.01, 999999)]
        public decimal TotalAmount { get; set; }

        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Required]
        public string Status { get; set; } = "Pending";

        public Customer? Customer { get; set; }
    }
}