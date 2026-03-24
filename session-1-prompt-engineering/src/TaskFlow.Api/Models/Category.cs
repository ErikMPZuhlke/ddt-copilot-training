namespace TaskFlow.Api.Models;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = "#3B82F6";
    public List<TaskItem> Tasks { get; set; } = [];
}
