using TaskFlow.Api.DTOs;
using TaskFlow.Api.Services;

namespace TaskFlow.Api.Endpoints;

public static class TaskEndpoints
{
    public static void MapTaskEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/tasks").WithTags("Tasks");

        group.MapGet("/", async (string? status, string? sortBy, ITaskService taskService) =>
        {
            var tasks = await taskService.GetAllTasksAsync(status, sortBy);
            return Results.Ok(tasks);
        })
        .WithName("GetAllTasks")
        .WithDescription("Get all tasks with optional filtering and sorting");

        group.MapGet("/{id:int}", async (int id, ITaskService taskService) =>
        {
            var task = await taskService.GetTaskByIdAsync(id);
            return task is not null ? Results.Ok(task) : Results.NotFound();
        })
        .WithName("GetTaskById");

        group.MapPost("/", async (CreateTaskRequest request, ITaskService taskService) =>
        {
            try
            {
                var task = await taskService.CreateTaskAsync(request);
                return Results.Created($"/api/tasks/{task.Id}", task);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        })
        .WithName("CreateTask");

        group.MapPut("/{id:int}", async (int id, UpdateTaskRequest request, ITaskService taskService) =>
        {
            try
            {
                var task = await taskService.UpdateTaskAsync(id, request);
                return task is not null ? Results.Ok(task) : Results.NotFound();
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
        })
        .WithName("UpdateTask");

        group.MapDelete("/{id:int}", async (int id, ITaskService taskService) =>
        {
            var deleted = await taskService.DeleteTaskAsync(id);
            return deleted ? Results.NoContent() : Results.NotFound();
        })
        .WithName("DeleteTask");
    }
}
