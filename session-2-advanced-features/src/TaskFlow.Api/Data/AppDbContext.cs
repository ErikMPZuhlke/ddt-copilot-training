using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Models;

namespace TaskFlow.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Tag> Tags => Set<Tag>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TaskItem>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Title).IsRequired().HasMaxLength(200);
            entity.Property(t => t.Description).HasMaxLength(2000);
            entity.HasOne(t => t.Category)
                  .WithMany(c => c.Tasks)
                  .HasForeignKey(t => t.CategoryId)
                  .OnDelete(DeleteBehavior.SetNull);
            entity.HasMany(t => t.Tags)
                  .WithMany(t => t.Tasks);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
            entity.Property(c => c.Color).HasMaxLength(7);
        });

        modelBuilder.Entity<Tag>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Name).IsRequired().HasMaxLength(50);
            entity.HasIndex(t => t.Name).IsUnique();
        });

        // Seed data
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Work", Color = "#EF4444" },
            new Category { Id = 2, Name = "Personal", Color = "#3B82F6" },
            new Category { Id = 3, Name = "Learning", Color = "#10B981" }
        );

        modelBuilder.Entity<TaskItem>().HasData(
            new
            {
                Id = 1,
                Title = "Set up CI/CD pipeline",
                Description = "Configure GitHub Actions for the project",
                Status = TaskItemStatus.Pending,
                Priority = 5,
                CategoryId = (int?)1,
                CreatedAt = new DateTimeOffset(2025, 3, 1, 10, 0, 0, TimeSpan.Zero),
                DueDate = (DateTimeOffset?)new DateTimeOffset(2025, 3, 20, 17, 0, 0, TimeSpan.Zero)
            },
            new
            {
                Id = 2,
                Title = "Write unit tests for TaskService",
                Description = "Cover all CRUD operations with tests",
                Status = TaskItemStatus.InProgress,
                Priority = 4,
                CategoryId = (int?)1,
                CreatedAt = new DateTimeOffset(2025, 3, 5, 9, 0, 0, TimeSpan.Zero),
                DueDate = (DateTimeOffset?)new DateTimeOffset(2025, 4, 1, 17, 0, 0, TimeSpan.Zero)
            },
            new
            {
                Id = 3,
                Title = "Read 'Designing Data-Intensive Applications'",
                Description = (string?)null,
                Status = TaskItemStatus.Pending,
                Priority = 2,
                CategoryId = (int?)3,
                CreatedAt = new DateTimeOffset(2025, 3, 10, 8, 0, 0, TimeSpan.Zero),
                DueDate = (DateTimeOffset?)null
            },
            new
            {
                Id = 4,
                Title = "Grocery shopping",
                Description = (string?)"Buy ingredients for the week",
                Status = TaskItemStatus.Completed,
                Priority = 3,
                CategoryId = (int?)2,
                CreatedAt = new DateTimeOffset(2025, 3, 12, 7, 0, 0, TimeSpan.Zero),
                DueDate = (DateTimeOffset?)new DateTimeOffset(2025, 3, 13, 18, 0, 0, TimeSpan.Zero)
            }
        );
    }
}
