namespace GoalPlannerApi.Auth;

public class UserService : IUserService
{
    private readonly List<User> _users = new();

    public User? GetByUsername(string username) =>
        _users.Find(u => string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase));

    public User Create(string username, string passwordHash)
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = username,
            PasswordHash = passwordHash
        };
        _users.Add(user);
        return user;
    }
}
