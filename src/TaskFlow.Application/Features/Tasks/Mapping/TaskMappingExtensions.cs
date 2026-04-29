using TaskFlow.Application.Features.Tasks.Dtos;
using TaskFlow.Domain.Entities;

namespace TaskFlow.Application.Features.Tasks.Mapping;

public static class TaskMappingExtensions
{
    public static TaskDto ToDto(this TaskItem task) => new(
        task.Id,
        task.Title,
        task.Description,
        task.Status,
        task.Priority,
        task.DueDate,
        task.CompletedAt,
        task.CategoryId,
        task.Category?.Name,
        task.CreatedAt,
        task.UpdatedAt
    );
}
