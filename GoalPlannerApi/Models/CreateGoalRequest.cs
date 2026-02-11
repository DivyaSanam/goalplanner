namespace GoalPlannerApi.Models;

public record CreateGoalRequest(
    string Title,
    DateTime TargetDate,
    int ProgressPercentage = 0,
    bool IsArchived = false
);
