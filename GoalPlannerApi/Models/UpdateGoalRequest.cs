namespace GoalPlannerApi.Models;

public record UpdateGoalRequest(
    string? Title,
    DateTime? TargetDate,
    int? ProgressPercentage,
    bool? IsArchived
);
