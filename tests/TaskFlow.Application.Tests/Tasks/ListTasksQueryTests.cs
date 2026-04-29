using FluentAssertions;
using TaskFlow.Application.Features.Tasks.Queries.ListTasks;
using TaskFlow.Application.Tests.Common;
using TaskFlow.Domain.Entities;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Application.Tests.Tasks;

public class ListTasksQueryTests
{
    [Fact]
    public async Task Handle_returns_only_current_users_tasks()
    {
        await using var db = TestDbContext.CreateInMemory();
        db.Tasks.AddRange(
            new TaskItem { Title = "Alice 1", OwnerId = "alice" },
            new TaskItem { Title = "Alice 2", OwnerId = "alice" },
            new TaskItem { Title = "Bob 1", OwnerId = "bob" });
        await db.SaveChangesAsync();

        var handler = new ListTasksQueryHandler(db, new FakeCurrentUser("alice"));

        var result = await handler.Handle(
            new ListTasksQuery(null, null, null, null, null, null, false, 1, 20),
            CancellationToken.None);

        result.TotalCount.Should().Be(2);
        result.Items.Should().OnlyContain(t => t.Title.StartsWith("Alice"));
    }

    [Fact]
    public async Task Handle_filters_by_status_and_paginates()
    {
        await using var db = TestDbContext.CreateInMemory();
        for (int i = 0; i < 25; i++)
        {
            db.Tasks.Add(new TaskItem
            {
                Title = $"T{i}",
                OwnerId = "alice",
                Status = i % 2 == 0 ? TaskItemStatus.Done : TaskItemStatus.Todo
            });
        }
        await db.SaveChangesAsync();

        var handler = new ListTasksQueryHandler(db, new FakeCurrentUser("alice"));

        var page1 = await handler.Handle(
            new ListTasksQuery(null, TaskItemStatus.Done, null, null, null, null, false, 1, 5),
            CancellationToken.None);

        page1.TotalCount.Should().Be(13);
        page1.Items.Should().HaveCount(5);
        page1.HasNextPage.Should().BeTrue();
    }
}
