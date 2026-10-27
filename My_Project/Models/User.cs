using System.ComponentModel.DataAnnotations;

namespace My_Project.Models
{
    public class User
    {
        [Key]
        public int UserID { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public Teacher? Teacher { get; set; }
        public Student? Student { get; set; }
    }
}