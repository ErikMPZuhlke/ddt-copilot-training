using Microsoft.EntityFrameworkCore;
using TaskFlow.Api.Data;

namespace TaskFlow.Api.Endpoints;

public static class CategoryEndpoints
{
    public static void MapCategoryEndpoints(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/categories").WithTags("Categories");

        group.MapGet("/", async (AppDbContext db) =>
            Results.Ok(await db.Categories.ToListAsync()))
            .WithName("GetAllCategories");

        group.MapPost("/", async (TaskFlow.Api.Models.Category category, AppDbContext db) =>
        {
            db.Categories.Add(category);
            await db.SaveChangesAsync();
            return Results.Created($"/api/categories/{category.Id}", category);
        })
        .WithName("CreateCategory");
    }
}
