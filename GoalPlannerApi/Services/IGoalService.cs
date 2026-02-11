using GoalPlannerApi.Models;

namespace GoalPlannerApi.Services;

public interface IGoalService
{
    Task<IReadOnlyList<Goal>> GetAllAsync(Guid userId, CancellationToken ct = default);
    Task<Goal?> GetByIdAsync(Guid id, Guid userId, CancellationToken ct = default);
    Task<Goal> CreateAsync(CreateGoalRequest request, Guid userId, CancellationToken ct = default);
    Task<Goal?> UpdateAsync(Guid id, UpdateGoalRequest request, Guid userId, CancellationToken ct = default);
    Task<bool> DeleteAsync(Guid id, Guid userId, CancellationToken ct = default);
}
