namespace BlazorDemo.Models;

public class TaskItem
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Title { get; set; } = "";
    public bool IsComplete { get; set; }
}

