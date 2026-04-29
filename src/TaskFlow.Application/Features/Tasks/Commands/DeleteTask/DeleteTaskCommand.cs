using MediatR;
using Microsoft.EntityFrameworkCore;
using TaskFlow.Application.Common.Interfaces;
using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Application.Features.Tasks.Commands.DeleteTask;

public record DeleteTaskCommand(Guid Id) : IRequest<Unit>;

public class DeleteTaskCommandHandler(IApplicationDbContext db, ICurrentUser user)
    : IRequestHandler<DeleteTaskCommand, Unit>
{
    public async Task<Unit> Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
    {
        var userId = user.UserId ?? throw new ForbiddenAccessException();

        var task = await db.Tasks.FirstOrDefaultAsync(t => t.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.TaskItem), request.Id);

        if (task.OwnerId != userId)
            throw new ForbiddenAccessException();

        db.Tasks.Remove(task);
        await db.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
