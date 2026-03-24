using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Data;
using TaskFlow.Api.Endpoints;
using TaskFlow.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// EF Core — In-Memory database for workshop simplicity
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("TaskFlowDb"));

// Application services
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<ITaskService, TaskService>();

var app = builder.Build();

// Ensure the database is seeded
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// Map endpoints
app.MapTaskEndpoints();
app.MapCategoryEndpoints();
app.MapTagEndpoints();

app.Run();

// Make Program accessible for integration tests
public partial class Program;
