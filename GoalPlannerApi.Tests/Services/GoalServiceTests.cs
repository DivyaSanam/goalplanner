using GoalPlannerApi.Models;
using GoalPlannerApi.Services;
using Xunit;

namespace GoalPlannerApi.Tests.Services;

public class GoalServiceTests
{
    private const string UserId = "user-1";
    private const string OtherUserId = "user-2";

    [Fact]
    public void CreateGoal_AddsGoal()
    {
        var service = new GoalService();
        var targetDate = DateTime.UtcNow.AddDays(1);
        var request = new CreateGoalRequest(
            Title: "Learn C#",
            TargetDate: targetDate,
            ProgressPercentage: 0,
            IsArchived: false
        );

        var goal = service.Create(request, UserId);

        Assert.Equal(1, goal.Id);
        Assert.Equal(UserId, goal.UserId);
        Assert.Equal("Learn C#", goal.Title);
        Assert.Equal(targetDate, goal.TargetDate);
        Assert.Equal(0, goal.ProgressPercentage);
        Assert.False(goal.IsArchived);
    }

    [Fact]
    public void CreateGoal_TrimsTitle()
    {
        var service = new GoalService();
        var request = new CreateGoalRequest(
            Title: "  Padded Title  ",
            TargetDate: DateTime.UtcNow.AddDays(1),
            ProgressPercentage: 50
        );

        var goal = service.Create(request, UserId);

        Assert.Equal("Padded Title", goal.Title);
    }

    [Fact]
    public void CreateGoal_ThrowsWhenTitleIsNull()
    {
        var service = new GoalService();
        var request = new CreateGoalRequest(
            Title: null!,
            TargetDate: DateTime.UtcNow.AddDays(1)
        );

        Assert.Throws<ArgumentException>(() => service.Create(request, UserId));
    }

    [Fact]
    public void CreateGoal_ThrowsWhenTitleIsWhitespace()
    {
        var service = new GoalService();
        var request = new CreateGoalRequest(
            Title: "   ",
            TargetDate: DateTime.UtcNow.AddDays(1)
        );

        Assert.Throws<ArgumentException>(() => service.Create(request, UserId));
    }

    [Fact]
    public void CreateGoal_ThrowsWhenProgressPercentageLessThanZero()
    {
        var service = new GoalService();
        var request = new CreateGoalRequest(
            Title: "Valid",
            TargetDate: DateTime.UtcNow.AddDays(1),
            ProgressPercentage: -1
        );

        Assert.Throws<ArgumentException>(() => service.Create(request, UserId));
    }

    [Fact]
    public void CreateGoal_ThrowsWhenProgressPercentageGreaterThan100()
    {
        var service = new GoalService();
        var request = new CreateGoalRequest(
            Title: "Valid",
            TargetDate: DateTime.UtcNow.AddDays(1),
            ProgressPercentage: 101
        );

        Assert.Throws<ArgumentException>(() => service.Create(request, UserId));
    }

    [Fact]
    public void CreateGoal_ThrowsWhenTargetDateIsInThePast()
    {
        var service = new GoalService();
        var request = new CreateGoalRequest(
            Title: "Valid",
            TargetDate: DateTime.UtcNow.AddDays(-1),
            ProgressPercentage: 0
        );

        Assert.Throws<ArgumentException>(() => service.Create(request, UserId));
    }

    [Fact]
    public void GetAll_ReturnsCorrectCount()
    {
        var service = new GoalService();
        var request = new CreateGoalRequest(
            Title: "Goal 1",
            TargetDate: DateTime.UtcNow.AddDays(1)
        );

        Assert.Empty(service.GetAll(UserId));

        service.Create(request, UserId);
        Assert.Single(service.GetAll(UserId));

        service.Create(request with { Title = "Goal 2" }, UserId);
        Assert.Equal(2, service.GetAll(UserId).Count);
    }

    [Fact]
    public void GetAll_ReturnsOnlyGoalsForUser()
    {
        var service = new GoalService();
        service.Create(new CreateGoalRequest("User1 Goal", DateTime.UtcNow.AddDays(1)), UserId);
        service.Create(new CreateGoalRequest("User2 Goal", DateTime.UtcNow.AddDays(1)), OtherUserId);

        var user1Goals = service.GetAll(UserId);
        var user2Goals = service.GetAll(OtherUserId);

        Assert.Single(user1Goals);
        Assert.Equal("User1 Goal", user1Goals[0].Title);
        Assert.Single(user2Goals);
        Assert.Equal("User2 Goal", user2Goals[0].Title);
    }

    [Fact]
    public void GetById_ReturnsCorrectGoal()
    {
        var service = new GoalService();
        var request = new CreateGoalRequest(
            Title: "Find Me",
            TargetDate: DateTime.UtcNow.AddDays(1),
            ProgressPercentage: 75
        );
        var created = service.Create(request, UserId);

        var found = service.GetById(created.Id, UserId);

        Assert.NotNull(found);
        Assert.Equal(created.Id, found.Id);
        Assert.Equal("Find Me", found.Title);
        Assert.Equal(75, found.ProgressPercentage);
    }

    [Fact]
    public void GetById_ReturnsNullForNonExistentId()
    {
        var service = new GoalService();

        var result = service.GetById(999, UserId);

        Assert.Null(result);
    }

    [Fact]
    public void GetById_ReturnsNullWhenGoalBelongsToOtherUser()
    {
        var service = new GoalService();
        var created = service.Create(
            new CreateGoalRequest("Other User Goal", DateTime.UtcNow.AddDays(1)),
            OtherUserId
        );

        var result = service.GetById(created.Id, UserId);

        Assert.Null(result);
    }

    [Fact]
    public void UpdateGoal_ModifiesProperties()
    {
        var service = new GoalService();
        var createRequest = new CreateGoalRequest(
            Title: "Original Title",
            TargetDate: DateTime.UtcNow.AddDays(1),
            ProgressPercentage: 10,
            IsArchived: false
        );
        var created = service.Create(createRequest, UserId);

        var updateRequest = new UpdateGoalRequest(
            Title: "Updated Title",
            TargetDate: DateTime.UtcNow.AddDays(2),
            ProgressPercentage: 90,
            IsArchived: true
        );

        var updated = service.Update(created.Id, updateRequest, UserId);

        Assert.NotNull(updated);
        Assert.Equal(created.Id, updated.Id);
        Assert.Equal("Updated Title", updated.Title);
        Assert.Equal(updateRequest.TargetDate, updated.TargetDate);
        Assert.Equal(90, updated.ProgressPercentage);
        Assert.True(updated.IsArchived);
    }

    [Fact]
    public void UpdateGoal_PreservesUnchangedProperties()
    {
        var service = new GoalService();
        var targetDate = DateTime.UtcNow.AddDays(1);
        var createRequest = new CreateGoalRequest(
            Title: "Keep Title",
            TargetDate: targetDate,
            ProgressPercentage: 50,
            IsArchived: false
        );
        var created = service.Create(createRequest, UserId);

        var updateRequest = new UpdateGoalRequest(
            Title: null,
            TargetDate: null,
            ProgressPercentage: null,
            IsArchived: null
        );

        var updated = service.Update(created.Id, updateRequest, UserId);

        Assert.NotNull(updated);
        Assert.Equal("Keep Title", updated.Title);
        Assert.Equal(targetDate, updated.TargetDate);
        Assert.Equal(50, updated.ProgressPercentage);
        Assert.False(updated.IsArchived);
    }

    [Fact]
    public void UpdateGoal_ReturnsNullForNonExistentId()
    {
        var service = new GoalService();
        var updateRequest = new UpdateGoalRequest("New", DateTime.UtcNow.AddDays(1), 100, true);

        var result = service.Update(999, updateRequest, UserId);

        Assert.Null(result);
    }

    [Fact]
    public void UpdateGoal_ReturnsNullWhenGoalBelongsToOtherUser()
    {
        var service = new GoalService();
        var created = service.Create(
            new CreateGoalRequest("Other User Goal", DateTime.UtcNow.AddDays(1)),
            OtherUserId
        );
        var updateRequest = new UpdateGoalRequest("Hacked", null, null, null);

        var result = service.Update(created.Id, updateRequest, UserId);

        Assert.Null(result);
        var otherUserGoal = service.GetById(created.Id, OtherUserId);
        Assert.NotNull(otherUserGoal);
        Assert.Equal("Other User Goal", otherUserGoal.Title);
    }

    [Fact]
    public void UpdateGoal_ThrowsWhenTitleIsWhitespace()
    {
        var service = new GoalService();
        var created = service.Create(new CreateGoalRequest("Title", DateTime.UtcNow.AddDays(1)), UserId);
        var updateRequest = new UpdateGoalRequest("   ", null, null, null);

        Assert.Throws<ArgumentException>(() => service.Update(created.Id, updateRequest, UserId));
    }

    [Fact]
    public void UpdateGoal_ThrowsWhenProgressPercentageLessThanZero()
    {
        var service = new GoalService();
        service.Create(new CreateGoalRequest("Title", DateTime.UtcNow.AddDays(1)), UserId);
        var updateRequest = new UpdateGoalRequest(null, null, -1, null);

        Assert.Throws<ArgumentException>(() => service.Update(1, updateRequest, UserId));
    }

    [Fact]
    public void UpdateGoal_ThrowsWhenProgressPercentageGreaterThan100()
    {
        var service = new GoalService();
        service.Create(new CreateGoalRequest("Title", DateTime.UtcNow.AddDays(1)), UserId);
        var updateRequest = new UpdateGoalRequest(null, null, 150, null);

        Assert.Throws<ArgumentException>(() => service.Update(1, updateRequest, UserId));
    }

    [Fact]
    public void DeleteGoal_RemovesGoal()
    {
        var service = new GoalService();
        var created = service.Create(new CreateGoalRequest("To Delete", DateTime.UtcNow.AddDays(1)), UserId);
        Assert.Single(service.GetAll(UserId));

        var result = service.Delete(created.Id, UserId);

        Assert.True(result);
        Assert.Empty(service.GetAll(UserId));
        Assert.Null(service.GetById(created.Id, UserId));
    }

    [Fact]
    public void DeleteGoal_ReturnsFalseForNonExistentId()
    {
        var service = new GoalService();

        var result = service.Delete(999, UserId);

        Assert.False(result);
    }

    [Fact]
    public void DeleteGoal_ReturnsFalseWhenGoalBelongsToOtherUser()
    {
        var service = new GoalService();
        var created = service.Create(
            new CreateGoalRequest("Other User Goal", DateTime.UtcNow.AddDays(1)),
            OtherUserId
        );

        var result = service.Delete(created.Id, UserId);

        Assert.False(result);
        Assert.Single(service.GetAll(OtherUserId));
    }
}
