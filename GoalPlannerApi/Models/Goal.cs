namespace GoalPlannerApi.Models;

public class Goal
{
    public Guid Id { get; set; }
    public required string Title { get; set; }
    public DateTime TargetDate { get; set; }
    public int ProgressPercentage { get; set; }
    public bool IsArchived { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
}
