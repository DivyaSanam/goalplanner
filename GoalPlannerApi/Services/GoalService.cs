using GoalPlannerApi.Models;

namespace GoalPlannerApi.Services;

public class GoalService : IGoalService
{
    private readonly List<Goal> _goals = [];
    private int _nextId = 1;
    private readonly object _lock = new();

    public IReadOnlyList<Goal> GetAll()
    {
        lock (_lock)
        {
            return _goals.ToList();
        }
    }

    public Goal? GetById(int id)
    {
        lock (_lock)
        {
            return _goals.Find(g => g.Id == id);
        }
    }

    public Goal Create(CreateGoalRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            throw new ArgumentException("Title cannot be null, empty, or whitespace.", nameof(request));

        if (request.ProgressPercentage is < 0 or > 100)
            throw new ArgumentException("ProgressPercentage must be between 0 and 100.", nameof(request));

        if (request.TargetDate.Date < DateTime.UtcNow.Date)
            throw new ArgumentException("TargetDate cannot be in the past.", nameof(request));

        lock (_lock)
        {
            var goal = new Goal(
                Id: _nextId++,
                request.Title.Trim(),
                request.TargetDate,
                request.ProgressPercentage,
                request.IsArchived
            );
            _goals.Add(goal);
            return goal;
        }
    }

    public Goal? Update(int id, UpdateGoalRequest request)
    {
        if (request.ProgressPercentage is { } pct && (pct < 0 || pct > 100))
            throw new ArgumentException("ProgressPercentage must be between 0 and 100.", nameof(request));

        if (request.Title is { } title && string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be null, empty, or whitespace.", nameof(request));

        lock (_lock)
        {
            var index = _goals.FindIndex(g => g.Id == id);
            if (index < 0)
                return null;

            var existing = _goals[index];
            var updated = new Goal(
                existing.Id,
                request.Title ?? existing.Title,
                request.TargetDate ?? existing.TargetDate,
                request.ProgressPercentage ?? existing.ProgressPercentage,
                request.IsArchived ?? existing.IsArchived
            );
            _goals[index] = updated;
            return updated;
        }
    }

    public bool Delete(int id)
    {
        lock (_lock)
        {
            return _goals.RemoveAll(g => g.Id == id) > 0;
        }
    }
}
