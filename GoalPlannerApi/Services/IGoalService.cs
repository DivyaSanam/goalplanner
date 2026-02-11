using GoalPlannerApi.Models;

namespace GoalPlannerApi.Services;

public interface IGoalService
{
    IReadOnlyList<Goal> GetAll();
    Goal? GetById(int id);
    Goal Create(CreateGoalRequest request);
    Goal? Update(int id, UpdateGoalRequest request);
    bool Delete(int id);
}
