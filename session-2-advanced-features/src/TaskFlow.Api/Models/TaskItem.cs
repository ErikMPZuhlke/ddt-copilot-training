namespace TaskFlow.Api.Models;

public class TaskItem
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public TaskItemStatus Status { get; set; } = TaskItemStatus.Pending;
    public int Priority { get; set; } = 3;
    public DateTimeOffset? DueDate { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }

    // Navigation
    public int? CategoryId { get; set; }
    public Category? Category { get; set; }

    // Tags (many-to-many)
    public List<Tag> Tags { get; set; } = [];

    public bool IsOverdue(TimeProvider time) =>
        DueDate.HasValue
        && DueDate.Value < time.GetUtcNow()
        && Status is not TaskItemStatus.Completed and not TaskItemStatus.Cancelled;
}
