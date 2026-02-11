namespace GoalPlannerApi.Models;

public record Goal(
    int Id,
    string Title,
    DateTime TargetDate,
    int ProgressPercentage,
    bool IsArchived
);
