namespace GoalPlannerApi.Models;

public record Goal(
    int Id,
    string UserId,
    string Title,
    DateTime TargetDate,
    int ProgressPercentage,
    bool IsArchived
);
