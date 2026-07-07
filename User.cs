using System.ComponentModel.DataAnnotations;

namespace MyfirstWebApp.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, DataType(DataType.Password)]
        public string PasswordHash { get; set; } = string.Empty; // Store protected hashes, never plain text!

        [Required, StringLength(50)]
        public string FullName { get; set; } = string.Empty;

        public string Role { get; set; } = "Customer"; // Customer or Admin
    }
}