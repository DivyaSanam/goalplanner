using GoalPlannerApi.Models;
using GoalPlannerApi.Services;
using Xunit;

namespace GoalPlannerApi.Tests.Services;

public class GoalServiceTests
{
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

        var goal = service.Create(request);

        Assert.Equal(1, goal.Id);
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

        var goal = service.Create(request);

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

        Assert.Throws<ArgumentException>(() => service.Create(request));
    }

    [Fact]
    public void CreateGoal_ThrowsWhenTitleIsWhitespace()
    {
        var service = new GoalService();
        var request = new CreateGoalRequest(
            Title: "   ",
            TargetDate: DateTime.UtcNow.AddDays(1)
        );

        Assert.Throws<ArgumentException>(() => service.Create(request));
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

        Assert.Throws<ArgumentException>(() => service.Create(request));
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

        Assert.Throws<ArgumentException>(() => service.Create(request));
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

        Assert.Throws<ArgumentException>(() => service.Create(request));
    }

    [Fact]
    public void GetAll_ReturnsCorrectCount()
    {
        var service = new GoalService();
        var request = new CreateGoalRequest(
            Title: "Goal 1",
            TargetDate: DateTime.UtcNow.AddDays(1)
        );

        Assert.Empty(service.GetAll());

        service.Create(request);
        Assert.Single(service.GetAll());

        service.Create(request with { Title = "Goal 2" });
        Assert.Equal(2, service.GetAll().Count);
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
        var created = service.Create(request);

        var found = service.GetById(created.Id);

        Assert.NotNull(found);
        Assert.Equal(created.Id, found.Id);
        Assert.Equal("Find Me", found.Title);
        Assert.Equal(75, found.ProgressPercentage);
    }

    [Fact]
    public void GetById_ReturnsNullForNonExistentId()
    {
        var service = new GoalService();

        var result = service.GetById(999);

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
        var created = service.Create(createRequest);

        var updateRequest = new UpdateGoalRequest(
            Title: "Updated Title",
            TargetDate: DateTime.UtcNow.AddDays(2),
            ProgressPercentage: 90,
            IsArchived: true
        );

        var updated = service.Update(created.Id, updateRequest);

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
        var created = service.Create(createRequest);

        var updateRequest = new UpdateGoalRequest(
            Title: null,
            TargetDate: null,
            ProgressPercentage: null,
            IsArchived: null
        );

        var updated = service.Update(created.Id, updateRequest);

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

        var result = service.Update(999, updateRequest);

        Assert.Null(result);
    }

    [Fact]
    public void UpdateGoal_ThrowsWhenTitleIsWhitespace()
    {
        var service = new GoalService();
        var created = service.Create(new CreateGoalRequest("Title", DateTime.UtcNow.AddDays(1)));
        var updateRequest = new UpdateGoalRequest("   ", null, null, null);

        Assert.Throws<ArgumentException>(() => service.Update(created.Id, updateRequest));
    }

    [Fact]
    public void UpdateGoal_ThrowsWhenProgressPercentageLessThanZero()
    {
        var service = new GoalService();
        service.Create(new CreateGoalRequest("Title", DateTime.UtcNow.AddDays(1)));
        var updateRequest = new UpdateGoalRequest(null, null, -1, null);

        Assert.Throws<ArgumentException>(() => service.Update(1, updateRequest));
    }

    [Fact]
    public void UpdateGoal_ThrowsWhenProgressPercentageGreaterThan100()
    {
        var service = new GoalService();
        service.Create(new CreateGoalRequest("Title", DateTime.UtcNow.AddDays(1)));
        var updateRequest = new UpdateGoalRequest(null, null, 150, null);

        Assert.Throws<ArgumentException>(() => service.Update(1, updateRequest));
    }

    [Fact]
    public void DeleteGoal_RemovesGoal()
    {
        var service = new GoalService();
        var created = service.Create(new CreateGoalRequest("To Delete", DateTime.UtcNow.AddDays(1)));
        Assert.Single(service.GetAll());

        var result = service.Delete(created.Id);

        Assert.True(result);
        Assert.Empty(service.GetAll());
        Assert.Null(service.GetById(created.Id));
    }

    [Fact]
    public void DeleteGoal_ReturnsFalseForNonExistentId()
    {
        var service = new GoalService();

        var result = service.Delete(999);

        Assert.False(result);
    }
}
