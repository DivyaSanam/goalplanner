using GoalPlannerApi.Models;

namespace GoalPlannerApi.Services;

public interface IGoalService
{
    IReadOnlyList<Goal> GetAll(string userId);
    Goal? GetById(int id, string userId);
    Goal Create(CreateGoalRequest request, string userId);
    Goal? Update(int id, UpdateGoalRequest request, string userId);
    bool Delete(int id, string userId);
}
