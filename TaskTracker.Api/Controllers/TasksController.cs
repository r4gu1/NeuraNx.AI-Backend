using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskTracker.Api.Data;
using TaskTracker.Api.Dtos;

namespace TaskTracker.Api.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly AppDbContext _db;

    public TasksController(AppDbContext db)
    {
        _db = db;
    }

    // GET /api/tasks?status=Todo&priority=High&projectId=1&sortBy=dueDate&sortDir=asc&page=1&pageSize=10
    [HttpGet]
    public async Task<ActionResult<PagedResult<TaskResponseDto>>> GetAll([FromQuery] TaskQueryParams query)
    {
        var tasksQuery = _db.Tasks.Include(t => t.Project).AsQueryable();

        // Filtering — each clause only applied if the caller actually asked for it.
        if (query.Status.HasValue)
        {
            tasksQuery = tasksQuery.Where(t => t.Status == query.Status.Value);
        }

        if (query.Priority.HasValue)
        {
            tasksQuery = tasksQuery.Where(t => t.Priority == query.Priority.Value);
        }

        if (query.ProjectId.HasValue)
        {
            tasksQuery = tasksQuery.Where(t => t.ProjectId == query.ProjectId.Value);
        }

        // Sorting — whitelist of sortable columns rather than a raw "ORDER BY {input}"
        // string, which would otherwise be a SQL-injection-shaped foot-gun.
        bool descending = string.Equals(query.SortDir, "desc", StringComparison.OrdinalIgnoreCase);

        tasksQuery = query.SortBy.ToLowerInvariant() switch
        {
            "priority" => descending
                ? tasksQuery.OrderByDescending(t => t.Priority)
                : tasksQuery.OrderBy(t => t.Priority),
            "createdat" => descending
                ? tasksQuery.OrderByDescending(t => t.CreatedAt)
                : tasksQuery.OrderBy(t => t.CreatedAt),
            _ => descending // default: dueDate
                ? tasksQuery.OrderByDescending(t => t.DueDate)
                : tasksQuery.OrderBy(t => t.DueDate),
        };

        // Pagination — Skip/Take translate to SQL OFFSET/FETCH, so the DB only
        // ever returns one page of rows, not the whole table.
        var totalCount = await tasksQuery.CountAsync();

        var items = await tasksQuery
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync();

        var result = new PagedResult<TaskResponseDto>
        {
            Items = items.Select(TaskResponseDto.FromEntity).ToList(),
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = totalCount
        };

        return Ok(result);
    }

    // GET /api/tasks/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TaskResponseDto>> GetById(int id)
    {
        var task = await _db.Tasks.Include(t => t.Project).FirstOrDefaultAsync(t => t.Id == id);

        if (task is null)
        {
            return NotFound(new { message = $"Task {id} not found." });
        }

        return Ok(TaskResponseDto.FromEntity(task));
    }

    // POST /api/tasks
    [HttpPost]
    public async Task<ActionResult<TaskResponseDto>> Create(TaskCreateDto dto)
    {
        // [Required]/[MaxLength] failures are caught automatically by [ApiController]
        // and turned into a 400 (see Program.cs InvalidModelStateResponseFactory).
        // This check is different: the request is *syntactically* valid (a real int
        // ProjectId was supplied) but *semantically* invalid (that project doesn't
        // exist) — that distinction is exactly what 422 is for, vs 400.
        var projectExists = await _db.Projects.AnyAsync(p => p.Id == dto.ProjectId);
        if (!projectExists)
        {
            return UnprocessableEntity(new
            {
                message = $"Project {dto.ProjectId} does not exist.",
                errors = new { ProjectId = new[] { "Must reference an existing project." } }
            });
        }

        var now = DateTime.UtcNow;
        var task = new Models.TaskItem
        {
            Title = dto.Title,
            Description = dto.Description,
            Status = dto.Status,
            Priority = dto.Priority,
            DueDate = dto.DueDate,
            ProjectId = dto.ProjectId,
            CreatedAt = now,
            UpdatedAt = now
        };

        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();
        await _db.Entry(task).Reference(t => t.Project).LoadAsync();

        var response = TaskResponseDto.FromEntity(task);
        return CreatedAtAction(nameof(GetById), new { id = task.Id }, response);
    }

    // PUT /api/tasks/5  — full replace
    [HttpPut("{id:int}")]
    public async Task<ActionResult<TaskResponseDto>> Update(int id, TaskUpdateDto dto)
    {
        var task = await _db.Tasks.FirstOrDefaultAsync(t => t.Id == id);
        if (task is null)
        {
            return NotFound(new { message = $"Task {id} not found." });
        }

        var projectExists = await _db.Projects.AnyAsync(p => p.Id == dto.ProjectId);
        if (!projectExists)
        {
            return UnprocessableEntity(new
            {
                message = $"Project {dto.ProjectId} does not exist.",
                errors = new { ProjectId = new[] { "Must reference an existing project." } }
            });
        }

        task.Title = dto.Title;
        task.Description = dto.Description;
        task.Status = dto.Status;
        task.Priority = dto.Priority;
        task.DueDate = dto.DueDate;
        task.ProjectId = dto.ProjectId;
        task.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        await _db.Entry(task).Reference(t => t.Project).LoadAsync();

        return Ok(TaskResponseDto.FromEntity(task));
    }

    // PATCH /api/tasks/5/status   { "status": "Done" }
    // Separate from PUT on purpose — the UI's "mark complete" action shouldn't
    // need to resend the whole task body just to flip one field.
    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<TaskResponseDto>> UpdateStatus(int id, TaskStatusUpdateDto dto)
    {
        var task = await _db.Tasks.Include(t => t.Project).FirstOrDefaultAsync(t => t.Id == id);
        if (task is null)
        {
            return NotFound(new { message = $"Task {id} not found." });
        }

        task.Status = dto.Status;
        task.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return Ok(TaskResponseDto.FromEntity(task));
    }

    // DELETE /api/tasks/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task is null)
        {
            return NotFound(new { message = $"Task {id} not found." });
        }

        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
