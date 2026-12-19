namespace TaskManager;

internal sealed class TaskItem
{
    public int Id { get; init; }
    public string Title { get; set; } = string.Empty;
    public DateOnly DueDate { get; set; }
    public bool IsCompleted { get; set; }
}
