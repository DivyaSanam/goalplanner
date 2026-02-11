using System.Security.Claims;
using GoalPlannerApi.Models;
using GoalPlannerApi.Services;

namespace GoalPlannerApi.Endpoints;

public static class GoalEndpoints
{
    private static string? GetUserId(HttpContext context)
    {
        var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? context.User.FindFirst("sub")?.Value;
        return userId;
    }

    public static void MapGoalEndpoints(this WebApplication app)
    {
        // GET all goals
        app.MapGet("/api/goals", (HttpContext context, IGoalService goalService) =>
        {
            var userId = GetUserId(context);
            if (string.IsNullOrEmpty(userId))
                return Results.Unauthorized();

            var goals = goalService.GetAll(userId);
            return Results.Ok(goals);
        })
        .WithName("GetGoals")
        .WithTags("Goals")
        .RequireAuthorization();

        // GET goal by id
        app.MapGet("/api/goals/{id:int}", (int id, HttpContext context, IGoalService goalService) =>
        {
            var userId = GetUserId(context);
            if (string.IsNullOrEmpty(userId))
                return Results.Unauthorized();

            var goal = goalService.GetById(id, userId);
            return goal is not null ? Results.Ok(goal) : Results.NotFound();
        })
        .WithName("GetGoalById")
        .WithTags("Goals")
        .RequireAuthorization();

        // POST create goal
        app.MapPost("/api/goals", (CreateGoalRequest request, HttpContext context, IGoalService goalService) =>
        {
            var userId = GetUserId(context);
            if (string.IsNullOrEmpty(userId))
                return Results.Unauthorized();

            try
            {
                var goal = goalService.Create(request, userId);
                return Results.Created($"/api/goals/{goal.Id}", goal);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(ex.Message);
            }
        })
        .WithName("CreateGoal")
        .WithTags("Goals")
        .RequireAuthorization();

        // PUT update goal
        app.MapPut("/api/goals/{id:int}", (int id, UpdateGoalRequest request, HttpContext context, IGoalService goalService) =>
        {
            var userId = GetUserId(context);
            if (string.IsNullOrEmpty(userId))
                return Results.Unauthorized();

            try
            {
                var goal = goalService.Update(id, request, userId);
                return goal is not null ? Results.Ok(goal) : Results.NotFound();
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(ex.Message);
            }
        })
        .WithName("UpdateGoal")
        .WithTags("Goals")
        .RequireAuthorization();

        // DELETE goal
        app.MapDelete("/api/goals/{id:int}", (int id, HttpContext context, IGoalService goalService) =>
        {
            var userId = GetUserId(context);
            if (string.IsNullOrEmpty(userId))
                return Results.Unauthorized();

            var deleted = goalService.Delete(id, userId);
            return deleted ? Results.NoContent() : Results.NotFound();
        })
        .WithName("DeleteGoal")
        .WithTags("Goals")
        .RequireAuthorization();
    }
}
