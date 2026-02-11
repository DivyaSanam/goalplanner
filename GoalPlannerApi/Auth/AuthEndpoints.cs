using Microsoft.AspNetCore.Mvc;

namespace GoalPlannerApi.Auth;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/auth").WithTags("Auth");

        group.MapPost("/register", (
            [FromBody] RegisterRequest request,
            IUserService userService) =>
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            {
                return Results.BadRequest("Username and password are required.");
            }

            if (userService.GetByUsername(request.Username) is not null)
            {
                return Results.Conflict("Username already exists.");
            }

            var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
            var user = userService.Create(request.Username, passwordHash);

            return Results.Created($"/api/auth/users/{user.Id}", new { id = user.Id, username = user.Username });
        })
        .WithName("Register")
        .Produces(StatusCodes.Status201Created)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status409Conflict);

        group.MapPost("/login", (
            [FromBody] LoginRequest request,
            IUserService userService,
            IJwtTokenService tokenService) =>
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            {
                return Results.BadRequest("Username and password are required.");
            }

            var user = userService.GetByUsername(request.Username);
            if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            {
                return Results.Unauthorized();
            }

            var token = tokenService.GenerateToken(user.Username, user.Id);
            return Results.Ok(new { token });
        })
        .WithName("Login")
        .Produces<LoginResponse>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status401Unauthorized);
    }
}

public record RegisterRequest(string Username, string Password);

public record LoginRequest(string Username, string Password);

public record LoginResponse(string Token);
