namespace TaskFlow.Application.Features.Categories.Dtos;

public record CategoryDto(Guid Id, string Name, string? Color, int TaskCount);
