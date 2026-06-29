using TaskTracker.Api.Models;

namespace TaskTracker.Api.Dtos;

public class ProjectResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public int TaskCount { get; set; }

    public static ProjectResponseDto FromEntity(Project project) => new()
    {
        Id = project.Id,
        Name = project.Name,
        Description = project.Description,
        CreatedAt = project.CreatedAt,
        TaskCount = project.Tasks?.Count ?? 0
    };
}
