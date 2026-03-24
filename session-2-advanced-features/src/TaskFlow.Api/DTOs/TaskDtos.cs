namespace TaskFlow.Api.DTOs;

public record CreateTaskRequest(
    string Title,
    string? Description = null,
    int? CategoryId = null,
    int Priority = 3,
    DateTimeOffset? DueDate = null,
    List<string>? Tags = null);

public record UpdateTaskRequest(
    string? Title = null,
    string? Description = null,
    int? CategoryId = null,
    int? Priority = null,
    TaskFlow.Api.Models.TaskItemStatus? Status = null,
    DateTimeOffset? DueDate = null,
    List<string>? Tags = null);

public record TaskResponse(
    int Id,
    string Title,
    string? Description,
    string Status,
    int Priority,
    DateTimeOffset? DueDate,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt,
    bool IsOverdue,
    string? CategoryName,
    List<string> Tags);
