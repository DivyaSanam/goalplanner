using System.Security.Claims;
using GoalPlannerApi.Models;
using GoalPlannerApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GoalPlannerApi.Endpoints;

public static class GoalEndpoints
{
    public static void MapGoalEndpoints(this WebApplication app)
    {
        var goalGroup = app.MapGroup("/api/goals")
            .WithTags("Goals")
            .RequireAuthorization();

        goalGroup.MapGet("/", async (
            HttpContext httpContext,
            IGoalService goalService,
            CancellationToken ct) =>
        {
            var userId = GetUserId(httpContext);
            if (userId is null) return Results.Unauthorized();

            var goals = await goalService.GetAllAsync(userId.Value, ct);
            return Results.Ok(goals);
        })
        .WithName("GetGoals");

        goalGroup.MapGet("/{id:guid}", async (
            Guid id,
            HttpContext httpContext,
            IGoalService goalService,
            CancellationToken ct) =>
        {
            var userId = GetUserId(httpContext);
            if (userId is null) return Results.Unauthorized();

            var goal = await goalService.GetByIdAsync(id, userId.Value, ct);
            return goal is not null ? Results.Ok(goal) : Results.NotFound();
        })
        .WithName("GetGoalById");

        goalGroup.MapPost("/", async (
            [FromBody] CreateGoalRequest request,
            HttpContext httpContext,
            IGoalService goalService,
            CancellationToken ct) =>
        {
            var userId = GetUserId(httpContext);
            if (userId is null) return Results.Unauthorized();

            try
            {
                var goal = await goalService.CreateAsync(request, userId.Value, ct);
                return Results.Created($"/api/goals/{goal.Id}", goal);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(ex.Message);
            }
        })
        .WithName("CreateGoal");

        goalGroup.MapPut("/{id:guid}", async (
            Guid id,
            [FromBody] UpdateGoalRequest request,
            HttpContext httpContext,
            IGoalService goalService,
            CancellationToken ct) =>
        {
            var userId = GetUserId(httpContext);
            if (userId is null) return Results.Unauthorized();

            try
            {
                var goal = await goalService.UpdateAsync(id, request, userId.Value, ct);
                return goal is not null ? Results.Ok(goal) : Results.NotFound();
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(ex.Message);
            }
        })
        .WithName("UpdateGoal");

        goalGroup.MapDelete("/{id:guid}", async (
            Guid id,
            HttpContext httpContext,
            IGoalService goalService,
            CancellationToken ct) =>
        {
            var userId = GetUserId(httpContext);
            if (userId is null) return Results.Unauthorized();

            var deleted = await goalService.DeleteAsync(id, userId.Value, ct);
            return deleted ? Results.NoContent() : Results.NotFound();
        })
        .WithName("DeleteGoal");
    }

    private static Guid? GetUserId(HttpContext httpContext)
    {
        var userIdClaim = httpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? httpContext.User.FindFirst("sub")?.Value;

        return Guid.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}
