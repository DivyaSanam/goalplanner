using GoalPlannerApi.Data;
using GoalPlannerApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GoalPlannerApi.Services;

public class GoalService : IGoalService
{
    private readonly AppDbContext _db;

    public GoalService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<Goal>> GetAllAsync(Guid userId, CancellationToken ct = default)
    {
        return await _db.Goals
            .Where(g => g.UserId == userId)
            .OrderBy(g => g.TargetDate)
            .ToListAsync(ct);
    }

    public async Task<Goal?> GetByIdAsync(Guid id, Guid userId, CancellationToken ct = default)
    {
        return await _db.Goals
            .FirstOrDefaultAsync(g => g.Id == id && g.UserId == userId, ct);
    }

    public async Task<Goal> CreateAsync(CreateGoalRequest request, Guid userId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            throw new ArgumentException("Title cannot be null, empty, or whitespace.", nameof(request));

        if (request.ProgressPercentage is < 0 or > 100)
            throw new ArgumentException("ProgressPercentage must be between 0 and 100.", nameof(request));

        if (request.TargetDate.Date < DateTime.UtcNow.Date)
            throw new ArgumentException("TargetDate cannot be in the past.", nameof(request));

        var goal = new Goal
        {
            Id = Guid.NewGuid(),
            Title = request.Title.Trim(),
            TargetDate = request.TargetDate,
            ProgressPercentage = request.ProgressPercentage,
            IsArchived = request.IsArchived,
            UserId = userId
        };

        _db.Goals.Add(goal);
        await _db.SaveChangesAsync(ct);

        return goal;
    }

    public async Task<Goal?> UpdateAsync(Guid id, UpdateGoalRequest request, Guid userId, CancellationToken ct = default)
    {
        if (request.ProgressPercentage is { } pct && (pct < 0 || pct > 100))
            throw new ArgumentException("ProgressPercentage must be between 0 and 100.", nameof(request));

        if (request.Title is { } title && string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Title cannot be null, empty, or whitespace.", nameof(request));

        var existing = await _db.Goals.FirstOrDefaultAsync(g => g.Id == id && g.UserId == userId, ct);
        if (existing is null)
            return null;

        existing.Title = request.Title ?? existing.Title;
        existing.TargetDate = request.TargetDate ?? existing.TargetDate;
        existing.ProgressPercentage = request.ProgressPercentage ?? existing.ProgressPercentage;
        existing.IsArchived = request.IsArchived ?? existing.IsArchived;

        await _db.SaveChangesAsync(ct);

        return existing;
    }

    public async Task<bool> DeleteAsync(Guid id, Guid userId, CancellationToken ct = default)
    {
        var goal = await _db.Goals.FirstOrDefaultAsync(g => g.Id == id && g.UserId == userId, ct);
        if (goal is null)
            return false;

        _db.Goals.Remove(goal);
        await _db.SaveChangesAsync(ct);

        return true;
    }
}
