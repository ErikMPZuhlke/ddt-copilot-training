using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Data;
using TaskFlow.Api.DTOs;
using TaskFlow.Api.Models;
using TaskFlow.Api.Services;

namespace TaskFlow.Api.Tests;

public class TaskServiceTests
{
    private static (AppDbContext db, TaskService svc) CreateService(TimeProvider? time = null)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var db = new AppDbContext(options);
        db.Database.EnsureCreated();

        var svc = new TaskService(db, time ?? TimeProvider.System);
        return (db, svc);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsSeededTasks()
    {
        var (db, svc) = CreateService();

        var tasks = await svc.GetAllAsync();

        Assert.NotEmpty(tasks);
        Assert.Equal(4, tasks.Count);

        db.Dispose();
    }

    [Fact]
    public async Task CreateAsync_AddsNewTask()
    {
        var (db, svc) = CreateService();

        var result = await svc.CreateAsync(new CreateTaskRequest("New Task", Priority: 4));

        Assert.Equal("New Task", result.Title);
        Assert.Equal("Pending", result.Status);
        Assert.Equal(4, result.Priority);

        db.Dispose();
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenNotFound()
    {
        var (db, svc) = CreateService();

        var result = await svc.DeleteAsync(999);

        Assert.False(result);

        db.Dispose();
    }
}
