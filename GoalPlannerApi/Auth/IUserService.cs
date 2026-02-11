namespace GoalPlannerApi.Auth;

public interface IUserService
{
    User? GetByUsername(string username);
    User Create(string username, string passwordHash);
}
