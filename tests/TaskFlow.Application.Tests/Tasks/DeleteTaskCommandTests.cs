using FluentAssertions;
using TaskFlow.Application.Features.Tasks.Commands.DeleteTask;
using TaskFlow.Application.Tests.Common;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Application.Tests.Tasks;

public class DeleteTaskCommandTests
{
    [Fact]
    public async Task Handle_removes_task_when_owned_by_user()
    {
        await using var db = TestDbContext.CreateInMemory();
        var task = new TaskItem { Title = "Bye", OwnerId = "alice" };
        db.Tasks.Add(task);
        await db.SaveChangesAsync();

        var handler = new DeleteTaskCommandHandler(db, new FakeCurrentUser("alice"));
        await handler.Handle(new DeleteTaskCommand(task.Id), CancellationToken.None);

        db.Tasks.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_throws_when_other_user_tries_to_delete()
    {
        await using var db = TestDbContext.CreateInMemory();
        var task = new TaskItem { Title = "Mine", OwnerId = "alice" };
        db.Tasks.Add(task);
        await db.SaveChangesAsync();

        var handler = new DeleteTaskCommandHandler(db, new FakeCurrentUser("bob"));

        var act = async () => await handler.Handle(new DeleteTaskCommand(task.Id), CancellationToken.None);
        await act.Should().ThrowAsync<ForbiddenAccessException>();
    }
}
