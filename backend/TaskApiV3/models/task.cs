using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace TaskApiV3.Models
{
    public enum Priority
    {
        Low,
        Medium,
        High
    }

    public class TaskItem
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(100, MinimumLength = 3)]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        public bool IsDone { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? Deadline { get; set; }

        public string TagsSerialized { get; set; } = "[]";

        [NotMapped]
        public List<string> Tags
        {
            get => JsonSerializer.Deserialize<List<string>>(TagsSerialized) ?? new List<string>();
            set => TagsSerialized = JsonSerializer.Serialize(value);
        }

        public Priority PriorityLevel { get; set; } = Priority.Medium;

        public bool IsArchived { get; set; } = false;

        // Relación con usuario
        [Required]
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public User? User { get; set; }
    }

}
