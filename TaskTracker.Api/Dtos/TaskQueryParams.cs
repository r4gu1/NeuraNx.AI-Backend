using TaskTracker.Api.Models;

namespace TaskTracker.Api.Dtos;

/// <summary>Bound from the query string on GET /api/tasks.</summary>
public class TaskQueryParams
{
    public TaskState? Status { get; set; }
    public Priority? Priority { get; set; }
    public int? ProjectId { get; set; }

    /// <summary>dueDate (default) | priority | createdAt</summary>
    public string SortBy { get; set; } = "dueDate";

    /// <summary>asc (default) | desc</summary>
    public string SortDir { get; set; } = "asc";

    private int _page = 1;
    public int Page
    {
        get => _page;
        set => _page = value < 1 ? 1 : value;
    }

    private int _pageSize = 10;
    public int PageSize
    {
        get => _pageSize;
        // clamp so nobody can request page_size=100000 and hammer the DB
        set => _pageSize = value switch
        {
            < 1 => 10,
            > 50 => 50,
            _ => value
        };
    }
}
