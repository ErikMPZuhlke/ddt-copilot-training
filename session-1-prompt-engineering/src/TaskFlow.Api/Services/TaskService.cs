using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Data;
using TaskFlow.Api.DTOs;
using TaskFlow.Api.Models;

namespace TaskFlow.Api.Services;

// ----------------------------------------------------------------
// NOTE FOR WORKSHOP PARTICIPANTS:
// This service is intentionally written with several code smells
// and anti-patterns. Your job is to identify and refactor them
// using GitHub Copilot!
//
// Issues to look for:
//   - Old-style constructor (could use primary constructor)
//   - DateTime.Now usage (testability problem)
//   - In-memory filtering instead of database queries
//   - Repeated overdue-checking logic (DRY violation)
//   - String-based enum filtering with if/else chains
//   - Validation mixed with business logic
//   - No result pattern (throws raw exceptions)
//   - DTOs are mutable classes instead of records
// ----------------------------------------------------------------

public class TaskService : ITaskService
{
    private readonly AppDbContext _context;

    public TaskService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<TaskItem>> GetAllTasksAsync(string? status, string? sortBy)
    {
        // BUG: Loads ALL tasks into memory before filtering
        var tasks = await _context.Tasks.Include(t => t.Category).ToListAsync();

        // Filtering in memory instead of at the database
        if (status != null)
        {
            if (status == "pending")
                tasks = tasks.Where(t => t.Status == TaskItemStatus.Pending).ToList();
            else if (status == "in-progress")
                tasks = tasks.Where(t => t.Status == TaskItemStatus.InProgress).ToList();
            else if (status == "completed")
                tasks = tasks.Where(t => t.Status == TaskItemStatus.Completed).ToList();
            else if (status == "cancelled")
                tasks = tasks.Where(t => t.Status == TaskItemStatus.Cancelled).ToList();
        }

        // Repeated overdue-checking logic (copy-pasted in GetTaskByIdAsync too)
        for (int i = 0; i < tasks.Count; i++)
        {
            if (tasks[i].DueDate.HasValue
                && tasks[i].DueDate.Value < DateTime.Now
                && tasks[i].Status != TaskItemStatus.Completed
                && tasks[i].Status != TaskItemStatus.Cancelled)
            {
                tasks[i].IsOverdue = true;
            }
            else
            {
                tasks[i].IsOverdue = false;
            }
        }

        // String-based sorting with if/else chain
        if (sortBy == "dueDate")
            tasks = tasks.OrderBy(t => t.DueDate).ToList();
        else if (sortBy == "priority")
            tasks = tasks.OrderByDescending(t => t.Priority).ToList();
        else if (sortBy == "title")
            tasks = tasks.OrderBy(t => t.Title).ToList();
        else
            tasks = tasks.OrderByDescending(t => t.CreatedAt).ToList();

        return tasks;
    }

    public async Task<TaskItem?> GetTaskByIdAsync(int id)
    {
        var task = await _context.Tasks.Include(t => t.Category).FirstOrDefaultAsync(t => t.Id == id);

        // Duplicated overdue-check (same logic as GetAllTasksAsync)
        if (task != null)
        {
            if (task.DueDate.HasValue
                && task.DueDate.Value < DateTime.Now
                && task.Status != TaskItemStatus.Completed
                && task.Status != TaskItemStatus.Cancelled)
            {
                task.IsOverdue = true;
            }
            else
            {
                task.IsOverdue = false;
            }
        }

        return task;
    }

    public async Task<TaskItem> CreateTaskAsync(CreateTaskRequest request)
    {
        // Validation is mixed into the service instead of being separate
        if (string.IsNullOrWhiteSpace(request.Title))
            throw new ArgumentException("Title is required");
        if (request.Title.Length > 200)
            throw new ArgumentException("Title must be 200 characters or less");
        if (request.Priority < 1 || request.Priority > 5)
            throw new ArgumentException("Priority must be between 1 and 5");
        if (request.DueDate.HasValue && request.DueDate.Value < DateTime.Now)
            throw new ArgumentException("Due date cannot be in the past");

        if (request.CategoryId.HasValue)
        {
            var category = await _context.Categories.FindAsync(request.CategoryId.Value);
            if (category == null)
                throw new ArgumentException("Category not found");
        }

        var task = new TaskItem
        {
            Title = request.Title,
            Description = request.Description,
            CategoryId = request.CategoryId,
            Priority = request.Priority,
            DueDate = request.DueDate,
            Status = TaskItemStatus.Pending,
            CreatedAt = DateTime.Now,
            IsOverdue = false
        };

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();
        return task;
    }

    public async Task<TaskItem?> UpdateTaskAsync(int id, UpdateTaskRequest request)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null)
            return null;

        // Validation again mixed in
        if (request.Title != null)
        {
            if (string.IsNullOrWhiteSpace(request.Title))
                throw new ArgumentException("Title cannot be empty");
            if (request.Title.Length > 200)
                throw new ArgumentException("Title must be 200 characters or less");
            task.Title = request.Title;
        }

        if (request.Description != null)
            task.Description = request.Description;

        if (request.Priority.HasValue)
        {
            if (request.Priority.Value < 1 || request.Priority.Value > 5)
                throw new ArgumentException("Priority must be between 1 and 5");
            task.Priority = request.Priority.Value;
        }

        // Parsing status from string - fragile
        if (request.Status != null)
        {
            if (request.Status == "pending")
                task.Status = TaskItemStatus.Pending;
            else if (request.Status == "in-progress")
                task.Status = TaskItemStatus.InProgress;
            else if (request.Status == "completed")
                task.Status = TaskItemStatus.Completed;
            else if (request.Status == "cancelled")
                task.Status = TaskItemStatus.Cancelled;
            else
                throw new ArgumentException("Invalid status value");
        }

        if (request.DueDate.HasValue)
            task.DueDate = request.DueDate.Value;

        if (request.CategoryId.HasValue)
        {
            var category = await _context.Categories.FindAsync(request.CategoryId.Value);
            if (category == null)
                throw new ArgumentException("Category not found");
            task.CategoryId = request.CategoryId.Value;
        }

        task.UpdatedAt = DateTime.Now;
        await _context.SaveChangesAsync();

        return task;
    }

    public async Task<bool> DeleteTaskAsync(int id)
    {
        var task = await _context.Tasks.FindAsync(id);
        if (task == null)
            return false;

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();
        return true;
    }
}
