using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskTracker.Api.Data;
using TaskTracker.Api.Dtos;
using TaskTracker.Api.Models;

namespace TaskTracker.Api.Controllers;

[ApiController]
[Route("api/projects")]
public class ProjectsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProjectsController(AppDbContext db)
    {
        _db = db;
    }

    // GET /api/projects
    [HttpGet]
    public async Task<ActionResult<List<ProjectResponseDto>>> GetAll()
    {
        var projects = await _db.Projects
            .Include(p => p.Tasks)
            .OrderBy(p => p.Name)
            .ToListAsync();

        return Ok(projects.Select(ProjectResponseDto.FromEntity));
    }

    // GET /api/projects/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProjectResponseDto>> GetById(int id)
    {
        var project = await _db.Projects
            .Include(p => p.Tasks)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (project is null)
        {
            return NotFound(new { message = $"Project {id} not found." });
        }

        return Ok(ProjectResponseDto.FromEntity(project));
    }

    // POST /api/projects
    [HttpPost]
    public async Task<ActionResult<ProjectResponseDto>> Create(ProjectCreateDto dto)
    {
        var project = new Project
        {
            Name = dto.Name,
            Description = dto.Description
        };

        _db.Projects.Add(project);
        await _db.SaveChangesAsync();

        var response = ProjectResponseDto.FromEntity(project);
        return CreatedAtAction(nameof(GetById), new { id = project.Id }, response);
    }

    // DELETE /api/projects/5 — cascades to its tasks (see AppDbContext.OnDelete)
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var project = await _db.Projects.FindAsync(id);
        if (project is null)
        {
            return NotFound(new { message = $"Project {id} not found." });
        }

        _db.Projects.Remove(project);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
