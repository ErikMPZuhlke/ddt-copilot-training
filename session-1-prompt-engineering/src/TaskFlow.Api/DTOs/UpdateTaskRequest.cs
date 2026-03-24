namespace TaskFlow.Api.DTOs;

// TODO: Consider using a record type for immutability
public class UpdateTaskRequest
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public int? CategoryId { get; set; }
    public int? Priority { get; set; }
    public string? Status { get; set; }
    public DateTime? DueDate { get; set; }
}
