using GoalPlannerApi.Models;
using GoalPlannerApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace GoalPlannerApi.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        app.MapPost("/api/auth/register", async (
            [FromBody] RegisterRequest request,
            IAuthService authService,
            CancellationToken ct) =>
        {
            var result = await authService.RegisterAsync(request, ct);
            return result is not null ? Results.Ok(result) : Results.BadRequest("Invalid username or password, or username already taken.");
        })
        .WithName("Register")
        .WithTags("Auth")
        .AllowAnonymous();

        app.MapPost("/api/auth/login", async (
            [FromBody] LoginRequest request,
            IAuthService authService,
            CancellationToken ct) =>
        {
            var result = await authService.LoginAsync(request, ct);
            return result is not null ? Results.Ok(result) : Results.Unauthorized();
        })
        .WithName("Login")
        .WithTags("Auth")
        .AllowAnonymous();
    }
}
