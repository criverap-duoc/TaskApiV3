namespace TaskApiV3.DTOs
{
    public class TaskDto
    {
        public int Id { get; set; }
        public string  Title { get; set; } = string.Empty;
        public string  Description { get; set; } = string.Empty;
        public bool IsDone { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? Deadline { get; set; }
        public int PriorityLevel { get; set; } 
        public bool IsArchived { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
    }

    public class CreateTaskDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsDone { get; set; } = false;
        public DateTime? Deadline { get; set; }
        public int PriorityLevel { get; set; } = 1;
        public List<string>? Tags { get; set; } = new List<string>();
    }

}
