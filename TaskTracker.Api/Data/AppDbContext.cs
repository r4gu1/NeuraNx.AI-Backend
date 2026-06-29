using Microsoft.EntityFrameworkCore;
using TaskTracker.Api.Models;

namespace TaskTracker.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Project> Projects => Set<Project>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TaskItem>()
            .HasOne(t => t.Project)
            .WithMany(p => p.Tasks)
            .HasForeignKey(t => t.ProjectId)
            .OnDelete(DeleteBehavior.Cascade);

        // Bonus: composite index supporting the list endpoint's most common
        // access pattern — "give me tasks with status X, ordered by due date".
        // Without it, that query is a full table scan + sort on every request.
        modelBuilder.Entity<TaskItem>()
            .HasIndex(t => new { t.Status, t.DueDate })
            .HasDatabaseName("IX_Tasks_Status_DueDate");

        // Store enums as readable strings ("Todo", "High") instead of ints —
        // makes the raw DB rows and schema.sql self-explanatory, at a small
        // storage-size cost. Worth calling out as a trade-off in the README.
        modelBuilder.Entity<TaskItem>()
            .Property(t => t.Status)
            .HasConversion<string>();

        modelBuilder.Entity<TaskItem>()
            .Property(t => t.Priority)
            .HasConversion<string>();
    }
}
