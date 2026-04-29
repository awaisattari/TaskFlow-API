using FluentAssertions;
using TaskFlow.Application.Features.Tasks.Commands.UpdateTask;
using TaskFlow.Application.Tests.Common;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;
using TaskFlow.Domain.Exceptions;

namespace TaskFlow.Application.Tests.Tasks;

public class UpdateTaskCommandTests
{
    [Fact]
    public async Task Handle_marks_completion_timestamp_when_status_changes_to_done()
    {
        await using var db = TestDbContext.CreateInMemory();
        var task = new TaskItem { Title = "Old", OwnerId = "alice", Status = TaskItemStatus.InProgress };
        db.Tasks.Add(task);
        await db.SaveChangesAsync();

        var handler = new UpdateTaskCommandHandler(db, new FakeCurrentUser("alice"));

        var result = await handler.Handle(
            new UpdateTaskCommand(task.Id, "New", "desc", TaskItemStatus.Done, TaskPriority.Medium, null, null),
            CancellationToken.None);

        result.Status.Should().Be(TaskItemStatus.Done);
        result.CompletedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task Handle_throws_forbidden_when_user_does_not_own_task()
    {
        await using var db = TestDbContext.CreateInMemory();
        var task = new TaskItem { Title = "Mine", OwnerId = "alice" };
        db.Tasks.Add(task);
        await db.SaveChangesAsync();

        var handler = new UpdateTaskCommandHandler(db, new FakeCurrentUser("bob"));

        var act = async () => await handler.Handle(
            new UpdateTaskCommand(task.Id, "Hacked", null, TaskItemStatus.Done, TaskPriority.Low, null, null),
            CancellationToken.None);

        await act.Should().ThrowAsync<ForbiddenAccessException>();
    }

    [Fact]
    public async Task Handle_throws_notfound_for_missing_id()
    {
        await using var db = TestDbContext.CreateInMemory();
        var handler = new UpdateTaskCommandHandler(db, new FakeCurrentUser("alice"));

        var act = async () => await handler.Handle(
            new UpdateTaskCommand(Guid.NewGuid(), "X", null, TaskItemStatus.Todo, TaskPriority.Low, null, null),
            CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
