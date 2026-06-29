using System.ComponentModel.DataAnnotations;

namespace TaskTracker.Api.Models;

/// <summary>
/// Named "TaskItem" rather than "Task" because "Task" collides with
/// System.Threading.Tasks.Task, which every async controller action uses.
/// </summary>
public class TaskItem
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    public TaskState Status { get; set; } = TaskState.Todo;

    public Priority Priority { get; set; } = Priority.Medium;

    public DateTime? DueDate { get; set; }

    public int ProjectId { get; set; }
    public Project? Project { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
