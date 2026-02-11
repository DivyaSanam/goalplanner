using GoalPlannerApi.Models;
using GoalPlannerApi.Services;

namespace GoalPlannerApi.Endpoints;

public static class GoalEndpoints
{
    public static void MapGoalEndpoints(this WebApplication app)
    {
        // GET all goals
        app.MapGet("/api/goals", (IGoalService goalService) =>
        {
            var goals = goalService.GetAll();
            return Results.Ok(goals);
        })
        .WithName("GetGoals")
        .WithTags("Goals");

        // GET goal by id
        app.MapGet("/api/goals/{id:int}", (int id, IGoalService goalService) =>
        {
            var goal = goalService.GetById(id);
            return goal is not null ? Results.Ok(goal) : Results.NotFound();
        })
        .WithName("GetGoalById")
        .WithTags("Goals");

        // POST create goal
        app.MapPost("/api/goals", (CreateGoalRequest request, IGoalService goalService) =>
        {
            try
            {
                var goal = goalService.Create(request);
                return Results.Created($"/api/goals/{goal.Id}", goal);
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(ex.Message);
            }
        })
        .WithName("CreateGoal")
        .WithTags("Goals");

        // PUT update goal
        app.MapPut("/api/goals/{id:int}", (int id, UpdateGoalRequest request, IGoalService goalService) =>
        {
            try
            {
                var goal = goalService.Update(id, request);
                return goal is not null ? Results.Ok(goal) : Results.NotFound();
            }
            catch (ArgumentException ex)
            {
                return Results.BadRequest(ex.Message);
            }
        })
        .WithName("UpdateGoal")
        .WithTags("Goals");

        // DELETE goal
        app.MapDelete("/api/goals/{id:int}", (int id, IGoalService goalService) =>
        {
            var deleted = goalService.Delete(id);
            return deleted ? Results.NoContent() : Results.NotFound();
        })
        .WithName("DeleteGoal")
        .WithTags("Goals");
    }
}
