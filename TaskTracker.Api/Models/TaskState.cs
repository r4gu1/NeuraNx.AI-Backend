namespace TaskTracker.Api.Models;

/// <summary>
/// Workflow state of a task.
/// Named "TaskState" (not "TaskStatus") to avoid colliding with
/// System.Threading.Tasks.TaskStatus, which is already in scope in most
/// ASP.NET Core files via "using System.Threading.Tasks;".
/// </summary>
public enum TaskState
{
    Todo,
    Doing,
    Done
}
