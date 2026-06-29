using System.ComponentModel.DataAnnotations;
using TaskTracker.Api.Models;

namespace TaskTracker.Api.Dtos;

public class TaskStatusUpdateDto
{
    [Required]
    public TaskState Status { get; set; }
}
