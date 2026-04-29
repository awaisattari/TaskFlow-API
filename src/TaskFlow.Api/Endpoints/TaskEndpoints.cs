using MediatR;
using TaskFlow.Application.Features.Tasks.Commands.CreateTask;
using TaskFlow.Application.Features.Tasks.Commands.DeleteTask;
using TaskFlow.Application.Features.Tasks.Commands.UpdateTask;
using TaskFlow.Application.Features.Tasks.Queries.GetTaskById;
using TaskFlow.Application.Features.Tasks.Queries.GetTaskStats;
using TaskFlow.Application.Features.Tasks.Queries.ListTasks;
using TaskFlow.Domain.Enums;

namespace TaskFlow.Api.Endpoints;

public static class TaskEndpoints
{
    public static IEndpointRouteBuilder MapTaskEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/tasks").WithTags("Tasks").RequireAuthorization();

        group.MapGet("/", async (
            ISender sender,
            string? search,
            TaskItemStatus? status,
            TaskPriority? priority,
            Guid? categoryId,
            DateTime? dueBefore,
            string? sortBy,
            bool sortDescending = false,
            int page = 1,
            int pageSize = 20) =>
        {
            var result = await sender.Send(new ListTasksQuery(
                search, status, priority, categoryId, dueBefore, sortBy, sortDescending, page, pageSize));
            return Results.Ok(result);
        })
        .WithName("ListTasks")
        .WithSummary("List the current user's tasks with filtering, search, sort, and pagination.");

        group.MapGet("/stats", async (ISender sender) =>
            Results.Ok(await sender.Send(new GetTaskStatsQuery())))
            .WithName("GetTaskStats")
            .WithSummary("Get aggregate counts for the current user's tasks.");

        group.MapGet("/{id:guid}", async (Guid id, ISender sender) =>
            Results.Ok(await sender.Send(new GetTaskByIdQuery(id))))
            .WithName("GetTaskById");

        group.MapPost("/", async (CreateTaskCommand cmd, ISender sender) =>
        {
            var result = await sender.Send(cmd);
            return Results.Created($"/api/tasks/{result.Id}", result);
        })
        .WithName("CreateTask");

        group.MapPut("/{id:guid}", async (Guid id, UpdateTaskCommand cmd, ISender sender) =>
        {
            if (id != cmd.Id) return Results.BadRequest(new { error = "Route id and body id must match." });
            return Results.Ok(await sender.Send(cmd));
        })
        .WithName("UpdateTask");

        group.MapDelete("/{id:guid}", async (Guid id, ISender sender) =>
        {
            await sender.Send(new DeleteTaskCommand(id));
            return Results.NoContent();
        })
        .WithName("DeleteTask");

        return app;
    }
}
