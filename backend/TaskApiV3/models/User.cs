// backend\TaskApiV3\models\User.cs
using System.ComponentModel.DataAnnotations;

namespace TaskApiV3.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Username { get; set; } = "";

        [Required]
        public string Email { get; set; } = "";

        [Required]
        public string PasswordHash { get; set; } = "";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string Role { get; set; } = "User";

        public List<TaskItem> Tasks { get; set; } = new();
        public List<RefreshToken> RefreshTokens { get; set; } = new();

    }
}
