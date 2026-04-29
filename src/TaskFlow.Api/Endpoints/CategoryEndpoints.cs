using MediatR;
using TaskFlow.Application.Features.Categories.Commands;
using TaskFlow.Application.Features.Categories.Queries;

namespace TaskFlow.Api.Endpoints;

public static class CategoryEndpoints
{
    public static IEndpointRouteBuilder MapCategoryEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/categories").WithTags("Categories").RequireAuthorization();

        group.MapGet("/", async (ISender sender) =>
            Results.Ok(await sender.Send(new ListCategoriesQuery())))
            .WithName("ListCategories");

        group.MapPost("/", async (CreateCategoryCommand cmd, ISender sender) =>
        {
            var result = await sender.Send(cmd);
            return Results.Created($"/api/categories/{result.Id}", result);
        })
        .WithName("CreateCategory");

        group.MapDelete("/{id:guid}", async (Guid id, ISender sender) =>
        {
            await sender.Send(new DeleteCategoryCommand(id));
            return Results.NoContent();
        })
        .WithName("DeleteCategory");

        return app;
    }
}
