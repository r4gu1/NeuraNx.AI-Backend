using System.ComponentModel.DataAnnotations;

namespace TaskTracker.Api.Models;

public class Project
{
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation property — one project has many tasks
    public List<TaskItem> Tasks { get; set; } = new();
}
