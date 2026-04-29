using TaskFlow.Domain.Common;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Domain.Entities;

public class TaskItem : BaseEntity
{
    public required string Title { get; set; }
    public string? Description { get; set; }
    public TaskItemStatus Status { get; set; } = TaskItemStatus.Todo;
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public DateTime? DueDate { get; set; }
    public DateTime? CompletedAt { get; set; }

    public required string OwnerId { get; set; }

    public Guid? CategoryId { get; set; }
    public Category? Category { get; set; }

    public void MarkComplete()
    {
        Status = TaskItemStatus.Done;
        CompletedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Reopen()
    {
        Status = TaskItemStatus.Todo;
        CompletedAt = null;
        UpdatedAt = DateTime.UtcNow;
    }
}
