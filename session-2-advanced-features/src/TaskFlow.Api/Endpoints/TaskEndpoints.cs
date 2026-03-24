using TaskFlow.Api.DTOs;
using TaskFlow.Api.Models;
using TaskFlow.Api.Services;

namespace TaskFlow.Api.Endpoints;

public static class TaskEndpoints
{
    public static void MapTaskEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/tasks").WithTags("Tasks");

        group.MapGet("/", async (TaskItemStatus? status, string? sortBy, ITaskService svc) =>
            Results.Ok(await svc.GetAllAsync(status, sortBy)))
            .WithName("GetAllTasks");

        group.MapGet("/{id:int}", async (int id, ITaskService svc) =>
            await svc.GetByIdAsync(id) is { } task
                ? Results.Ok(task)
                : Results.NotFound())
            .WithName("GetTaskById");

        group.MapPost("/", async (CreateTaskRequest request, ITaskService svc) =>
        {
            var task = await svc.CreateAsync(request);
            return Results.Created($"/api/tasks/{task.Id}", task);
        })
        .WithName("CreateTask");

        group.MapPut("/{id:int}", async (int id, UpdateTaskRequest request, ITaskService svc) =>
            await svc.UpdateAsync(id, request) is { } task
                ? Results.Ok(task)
                : Results.NotFound())
            .WithName("UpdateTask");

        group.MapDelete("/{id:int}", async (int id, ITaskService svc) =>
            await svc.DeleteAsync(id) ? Results.NoContent() : Results.NotFound())
            .WithName("DeleteTask");
    }
}
