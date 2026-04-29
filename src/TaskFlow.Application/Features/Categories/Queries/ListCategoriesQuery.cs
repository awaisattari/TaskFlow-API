using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Common.Interfaces;
using TaskFlow.Application.Features.Categories.Dtos;
using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Application.Features.Categories.Queries;

public record ListCategoriesQuery() : IRequest<IReadOnlyList<CategoryDto>>;

public class ListCategoriesQueryHandler(IApplicationDbContext db, ICurrentUser user)
    : IRequestHandler<ListCategoriesQuery, IReadOnlyList<CategoryDto>>
{
    public async Task<IReadOnlyList<CategoryDto>> Handle(ListCategoriesQuery request, CancellationToken cancellationToken)
    {
        var userId = user.UserId ?? throw new ForbiddenAccessException();

        return await db.Categories
            .AsNoTracking()
            .Where(c => c.OwnerId == userId)
            .OrderBy(c => c.Name)
            .Select(c => new CategoryDto(c.Id, c.Name, c.Color, c.Tasks.Count))
            .ToListAsync(cancellationToken);
    }
}
