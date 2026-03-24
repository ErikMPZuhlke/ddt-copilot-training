using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Data;
using TaskFlow.Api.DTOs;
using TaskFlow.Api.Models;

namespace TaskFlow.Api.Services;

public sealed class TaskService(AppDbContext context, TimeProvider time) : ITaskService
{
    public async Task<List<TaskResponse>> GetAllAsync(TaskItemStatus? status = null, string? sortBy = null)
    {
        var query = context.Tasks
            .Include(t => t.Category)
            .Include(t => t.Tags)
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(t => t.Status == status.Value);

        query = sortBy switch
        {
            "dueDate"  => query.OrderBy(t => t.DueDate),
            "priority" => query.OrderByDescending(t => t.Priority),
            "title"    => query.OrderBy(t => t.Title),
            _          => query.OrderByDescending(t => t.CreatedAt)
        };

        var tasks = await query.ToListAsync();
        return tasks.Select(ToResponse).ToList();
    }

    public async Task<TaskResponse?> GetByIdAsync(int id)
    {
        var task = await context.Tasks
            .Include(t => t.Category)
            .Include(t => t.Tags)
            .FirstOrDefaultAsync(t => t.Id == id);

        return task is null ? null : ToResponse(task);
    }

    public async Task<TaskResponse> CreateAsync(CreateTaskRequest request)
    {
        if (request.CategoryId.HasValue)
        {
            var category = await context.Categories.FindAsync(request.CategoryId.Value);
            if (category is null)
                throw new ArgumentException("Category not found");
        }

        var tags = await ResolveTagsAsync(request.Tags);

        var task = new TaskItem
        {
            Title = request.Title,
            Description = request.Description,
            CategoryId = request.CategoryId,
            Priority = request.Priority,
            DueDate = request.DueDate,
            Status = TaskItemStatus.Pending,
            CreatedAt = time.GetUtcNow(),
            Tags = tags
        };

        context.Tasks.Add(task);
        await context.SaveChangesAsync();

        return ToResponse(task);
    }

    public async Task<TaskResponse?> UpdateAsync(int id, UpdateTaskRequest request)
    {
        var task = await context.Tasks
            .Include(t => t.Category)
            .Include(t => t.Tags)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (task is null)
            return null;

        if (request.Title is not null) task.Title = request.Title;
        if (request.Description is not null) task.Description = request.Description;
        if (request.Priority.HasValue) task.Priority = request.Priority.Value;
        if (request.Status.HasValue) task.Status = request.Status.Value;
        if (request.DueDate.HasValue) task.DueDate = request.DueDate.Value;

        if (request.CategoryId.HasValue)
        {
            var category = await context.Categories.FindAsync(request.CategoryId.Value);
            if (category is null)
                throw new ArgumentException("Category not found");
            task.CategoryId = request.CategoryId.Value;
        }

        if (request.Tags is not null)
            task.Tags = await ResolveTagsAsync(request.Tags);

        task.UpdatedAt = time.GetUtcNow();
        await context.SaveChangesAsync();

        return ToResponse(task);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var task = await context.Tasks.FindAsync(id);
        if (task is null) return false;

        context.Tasks.Remove(task);
        await context.SaveChangesAsync();
        return true;
    }

    private TaskResponse ToResponse(TaskItem task) => new(
        task.Id,
        task.Title,
        task.Description,
        task.Status.ToString(),
        task.Priority,
        task.DueDate,
        task.CreatedAt,
        task.UpdatedAt,
        task.IsOverdue(time),
        task.Category?.Name,
        task.Tags.Select(t => t.Name).ToList());

    private async Task<List<Tag>> ResolveTagsAsync(List<string>? tagNames)
    {
        if (tagNames is null or []) return [];

        var resolved = new List<Tag>();
        foreach (var name in tagNames.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            var tag = await context.Tags.FirstOrDefaultAsync(t => t.Name == name)
                      ?? new Tag { Name = name };
            resolved.Add(tag);
        }
        return resolved;
    }
}
