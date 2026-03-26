using System.ComponentModel.DataAnnotations;

namespace InventoryDB.Models
{
    public class Customer
    {
        public int Id { get; set; }

        [Required]
        public string? Name { get; set; }

        public bool IsActive { get; set; }

        public string? Username { get; set; }
        public string? PasswordHash { get; set; }
    }
}