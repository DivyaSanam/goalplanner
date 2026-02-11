namespace GoalPlannerApi.Auth;

public interface IJwtTokenService
{
    string GenerateToken(string username, Guid userId);
}
