using System.ComponentModel.DataAnnotations;

namespace InventoryDB.Models
{
    public class Admin
    {
        public int Id { get; set; }

        [Required]
        public string Username { get; set; } = "";

        [Required]
        public string PasswordHash { get; set; } = "";
    }
}