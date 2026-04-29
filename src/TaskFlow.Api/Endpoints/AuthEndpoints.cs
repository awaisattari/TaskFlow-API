using MediatR;
using TaskFlow.Application.Features.Auth.Login;
using TaskFlow.Application.Features.Auth.Register;

namespace TaskFlow.Api.Endpoints;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/auth").WithTags("Auth");

        group.MapPost("/register", async (RegisterCommand cmd, ISender sender) =>
            Results.Ok(await sender.Send(cmd)))
            .WithName("Register")
            .WithSummary("Register a new user and receive a JWT.");

        group.MapPost("/login", async (LoginCommand cmd, ISender sender) =>
            Results.Ok(await sender.Send(cmd)))
            .WithName("Login")
            .WithSummary("Authenticate and receive a JWT.");

        return app;
    }
}
