using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Common.Interfaces;
using TaskFlow.Domain.Enums;
using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Application.Features.Tasks.Queries.GetTaskStats;

public record TaskStatsDto(
    int Total,
    int Todo,
    int InProgress,
    int InReview,
    int Done,
    int Overdue,
    int DueToday
);

public record GetTaskStatsQuery() : IRequest<TaskStatsDto>;

public class GetTaskStatsQueryHandler(IApplicationDbContext db, ICurrentUser user)
    : IRequestHandler<GetTaskStatsQuery, TaskStatsDto>
{
    public async Task<TaskStatsDto> Handle(GetTaskStatsQuery request, CancellationToken cancellationToken)
    {
        var userId = user.UserId ?? throw new ForbiddenAccessException();

        var now = DateTime.UtcNow;
        var endOfToday = now.Date.AddDays(1);

        var grouped = await db.Tasks
            .AsNoTracking()
            .Where(t => t.OwnerId == userId)
            .GroupBy(_ => 1)
            .Select(g => new
            {
                Total = g.Count(),
                Todo = g.Count(t => t.Status == TaskItemStatus.Todo),
                InProgress = g.Count(t => t.Status == TaskItemStatus.InProgress),
                InReview = g.Count(t => t.Status == TaskItemStatus.InReview),
                Done = g.Count(t => t.Status == TaskItemStatus.Done),
                Overdue = g.Count(t => t.DueDate != null && t.DueDate < now && t.Status != TaskItemStatus.Done),
                DueToday = g.Count(t => t.DueDate != null && t.DueDate >= now.Date && t.DueDate < endOfToday && t.Status != TaskItemStatus.Done)
            })
            .FirstOrDefaultAsync(cancellationToken);

        return grouped is null
            ? new TaskStatsDto(0, 0, 0, 0, 0, 0, 0)
            : new TaskStatsDto(grouped.Total, grouped.Todo, grouped.InProgress, grouped.InReview, grouped.Done, grouped.Overdue, grouped.DueToday);
    }
}
