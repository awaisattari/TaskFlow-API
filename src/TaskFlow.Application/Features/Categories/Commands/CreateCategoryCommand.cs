using FluentValidation;
using MediatR;
using TaskFlow.Application.Common.Interfaces;
using TaskFlow.Application.Features.Categories.Dtos;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Application.Features.Categories.Commands;

public record CreateCategoryCommand(string Name, string? Color) : IRequest<CategoryDto>;

public class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
{
    public CreateCategoryCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(80);
        RuleFor(x => x.Color).Matches("^#([A-Fa-f0-9]{6})$").When(x => !string.IsNullOrEmpty(x.Color))
            .WithMessage("Color must be a hex code like #1A2B3C.");
    }
}

public class CreateCategoryCommandHandler(IApplicationDbContext db, ICurrentUser user)
    : IRequestHandler<CreateCategoryCommand, CategoryDto>
{
    public async Task<CategoryDto> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        var userId = user.UserId ?? throw new ForbiddenAccessException();
        var category = new Category { Name = request.Name, Color = request.Color, OwnerId = userId };
        db.Categories.Add(category);
        await db.SaveChangesAsync(cancellationToken);
        return new CategoryDto(category.Id, category.Name, category.Color, 0);
    }
}
