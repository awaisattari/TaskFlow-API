using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Common.Interfaces;
using TaskFlow.Application.Common.Models;
using TaskFlow.Application.Features.Tasks.Dtos;
using TaskFlow.Application.Features.Tasks.Mapping;
using TaskFlow.Domain.Enums;
using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Application.Features.Tasks.Queries.ListTasks;

public record ListTasksQuery(
    string? Search,
    TaskItemStatus? Status,
    TaskPriority? Priority,
    Guid? CategoryId,
    DateTime? DueBefore,
    string? SortBy,
    bool SortDescending,
    int Page,
    int PageSize
) : IRequest<PagedResult<TaskDto>>;

public class ListTasksQueryValidator : AbstractValidator<ListTasksQuery>
{
    public ListTasksQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThan(0);
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
    }
}

public class ListTasksQueryHandler(IApplicationDbContext db, ICurrentUser user)
    : IRequestHandler<ListTasksQuery, PagedResult<TaskDto>>
{
    public async Task<PagedResult<TaskDto>> Handle(ListTasksQuery request, CancellationToken cancellationToken)
    {
        var userId = user.UserId ?? throw new ForbiddenAccessException();

        var query = db.Tasks
            .AsNoTracking()
            .Include(t => t.Category)
            .Where(t => t.OwnerId == userId);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var term = request.Search.Trim();
            query = query.Where(t =>
                EF.Functions.Like(t.Title, $"%{term}%") ||
                (t.Description != null && EF.Functions.Like(t.Description, $"%{term}%")));
        }

        if (request.Status.HasValue)
            query = query.Where(t => t.Status == request.Status.Value);

        if (request.Priority.HasValue)
            query = query.Where(t => t.Priority == request.Priority.Value);

        if (request.CategoryId.HasValue)
            query = query.Where(t => t.CategoryId == request.CategoryId.Value);

        if (request.DueBefore.HasValue)
            query = query.Where(t => t.DueDate != null && t.DueDate < request.DueBefore.Value);

        query = (request.SortBy?.ToLowerInvariant(), request.SortDescending) switch
        {
            ("title", true) => query.OrderByDescending(t => t.Title),
            ("title", false) => query.OrderBy(t => t.Title),
            ("priority", true) => query.OrderByDescending(t => t.Priority),
            ("priority", false) => query.OrderBy(t => t.Priority),
            ("duedate", true) => query.OrderByDescending(t => t.DueDate),
            ("duedate", false) => query.OrderBy(t => t.DueDate),
            (_, true) => query.OrderByDescending(t => t.CreatedAt),
            _ => query.OrderByDescending(t => t.CreatedAt)
        };

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<TaskDto>
        {
            Items = items.Select(t => t.ToDto()).ToList(),
            Page = request.Page,
            PageSize = request.PageSize,
            TotalCount = total
        };
    }
}
