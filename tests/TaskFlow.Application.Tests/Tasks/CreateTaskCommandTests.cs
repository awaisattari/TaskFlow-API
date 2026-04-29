using FluentAssertions;
using TaskFlow.Application.Features.Tasks.Commands.CreateTask;
using TaskFlow.Application.Tests.Common;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.Tests.Tasks;

public class CreateTaskCommandTests
{
    [Fact]
    public async Task Handle_persists_task_owned_by_current_user()
    {
        await using var db = TestDbContext.CreateInMemory();
        var user = new FakeCurrentUser("alice");
        var handler = new CreateTaskCommandHandler(db, user);

        var cmd = new CreateTaskCommand("Ship portfolio", "polish README", TaskPriority.High, DateTime.UtcNow.AddDays(2), null);
        var result = await handler.Handle(cmd, CancellationToken.None);

        result.Title.Should().Be("Ship portfolio");
        result.Priority.Should().Be(TaskPriority.High);
        result.Status.Should().Be(TaskItemStatus.Todo);
        db.Tasks.Should().ContainSingle(t => t.OwnerId == "alice" && t.Title == "Ship portfolio");
    }

    [Fact]
    public void Validator_rejects_empty_title()
    {
        var validator = new CreateTaskCommandValidator();
        var result = validator.Validate(new CreateTaskCommand("", null, TaskPriority.Medium, null, null));
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(CreateTaskCommand.Title));
    }
}
