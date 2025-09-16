using System.ComponentModel.DataAnnotations;

namespace TodoApi.Models
{
    public enum TaskStatus { Pending, Completed }

    public class TaskItem
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();
        [Required]
        public string Title { get; set; } = "";
        public string? Description { get; set; }
        public TaskStatus Status { get; set; } = TaskStatus.Pending;
    }
}