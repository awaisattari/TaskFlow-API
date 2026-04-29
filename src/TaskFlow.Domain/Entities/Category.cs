using TaskFlow.Domain.Common;

namespace TaskFlow.Domain.Entities;

public class Category : BaseEntity
{
    public required string Name { get; set; }
    public string? Color { get; set; }
    public required string OwnerId { get; set; }

    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}
