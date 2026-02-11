using GoalPlannerApi.Data;
using GoalPlannerApi.Models;
using GoalPlannerApi.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace GoalPlannerApi.Tests.Services;

public class GoalServiceTests
{
    private static (AppDbContext Db, Guid UserId) CreateTestContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;

        var db = new AppDbContext(options);
        db.Database.EnsureCreated();

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "testuser",
            PasswordHash = "hash"
        };
        db.Users.Add(user);
        db.SaveChanges();

        return (db, user.Id);
    }

    [Fact]
    public async Task CreateGoal_AddsGoal()
    {
        var (db, userId) = CreateTestContext(nameof(CreateGoal_AddsGoal));
        var service = new GoalService(db);
        var targetDate = DateTime.UtcNow.AddDays(1);
        var request = new CreateGoalRequest(
            Title: "Learn C#",
            TargetDate: targetDate,
            ProgressPercentage: 0,
            IsArchived: false
        );

        var goal = await service.CreateAsync(request, userId);

        Assert.NotEqual(Guid.Empty, goal.Id);
        Assert.Equal("Learn C#", goal.Title);
        Assert.Equal(targetDate, goal.TargetDate);
        Assert.Equal(0, goal.ProgressPercentage);
        Assert.False(goal.IsArchived);
        Assert.Equal(userId, goal.UserId);
    }

    [Fact]
    public async Task CreateGoal_TrimsTitle()
    {
        var (db, userId) = CreateTestContext(nameof(CreateGoal_TrimsTitle));
        var service = new GoalService(db);
        var request = new CreateGoalRequest(
            Title: "  Padded Title  ",
            TargetDate: DateTime.UtcNow.AddDays(1),
            ProgressPercentage: 50
        );

        var goal = await service.CreateAsync(request, userId);

        Assert.Equal("Padded Title", goal.Title);
    }

    [Fact]
    public async Task CreateGoal_ThrowsWhenTitleIsNull()
    {
        var (db, userId) = CreateTestContext(nameof(CreateGoal_ThrowsWhenTitleIsNull));
        var service = new GoalService(db);
        var request = new CreateGoalRequest(
            Title: null!,
            TargetDate: DateTime.UtcNow.AddDays(1)
        );

        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(request, userId));
    }

    [Fact]
    public async Task CreateGoal_ThrowsWhenTitleIsWhitespace()
    {
        var (db, userId) = CreateTestContext(nameof(CreateGoal_ThrowsWhenTitleIsWhitespace));
        var service = new GoalService(db);
        var request = new CreateGoalRequest(
            Title: "   ",
            TargetDate: DateTime.UtcNow.AddDays(1)
        );

        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(request, userId));
    }

    [Fact]
    public async Task CreateGoal_ThrowsWhenProgressPercentageLessThanZero()
    {
        var (db, userId) = CreateTestContext(nameof(CreateGoal_ThrowsWhenProgressPercentageLessThanZero));
        var service = new GoalService(db);
        var request = new CreateGoalRequest(
            Title: "Valid",
            TargetDate: DateTime.UtcNow.AddDays(1),
            ProgressPercentage: -1
        );

        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(request, userId));
    }

    [Fact]
    public async Task CreateGoal_ThrowsWhenProgressPercentageGreaterThan100()
    {
        var (db, userId) = CreateTestContext(nameof(CreateGoal_ThrowsWhenProgressPercentageGreaterThan100));
        var service = new GoalService(db);
        var request = new CreateGoalRequest(
            Title: "Valid",
            TargetDate: DateTime.UtcNow.AddDays(1),
            ProgressPercentage: 101
        );

        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(request, userId));
    }

    [Fact]
    public async Task CreateGoal_ThrowsWhenTargetDateIsInThePast()
    {
        var (db, userId) = CreateTestContext(nameof(CreateGoal_ThrowsWhenTargetDateIsInThePast));
        var service = new GoalService(db);
        var request = new CreateGoalRequest(
            Title: "Valid",
            TargetDate: DateTime.UtcNow.AddDays(-1),
            ProgressPercentage: 0
        );

        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateAsync(request, userId));
    }

    [Fact]
    public async Task GetAll_ReturnsCorrectCount()
    {
        var (db, userId) = CreateTestContext(nameof(GetAll_ReturnsCorrectCount));
        var service = new GoalService(db);
        var request = new CreateGoalRequest(
            Title: "Goal 1",
            TargetDate: DateTime.UtcNow.AddDays(1)
        );

        var empty = await service.GetAllAsync(userId);
        Assert.Empty(empty);

        await service.CreateAsync(request, userId);
        var one = await service.GetAllAsync(userId);
        Assert.Single(one);

        await service.CreateAsync(request with { Title = "Goal 2" }, userId);
        var two = await service.GetAllAsync(userId);
        Assert.Equal(2, two.Count);
    }

    [Fact]
    public async Task GetById_ReturnsCorrectGoal()
    {
        var (db, userId) = CreateTestContext(nameof(GetById_ReturnsCorrectGoal));
        var service = new GoalService(db);
        var request = new CreateGoalRequest(
            Title: "Find Me",
            TargetDate: DateTime.UtcNow.AddDays(1),
            ProgressPercentage: 75
        );
        var created = await service.CreateAsync(request, userId);

        var found = await service.GetByIdAsync(created.Id, userId);

        Assert.NotNull(found);
        Assert.Equal(created.Id, found.Id);
        Assert.Equal("Find Me", found.Title);
        Assert.Equal(75, found.ProgressPercentage);
    }

    [Fact]
    public async Task GetById_ReturnsNullForNonExistentId()
    {
        var (db, userId) = CreateTestContext(nameof(GetById_ReturnsNullForNonExistentId));
        var service = new GoalService(db);

        var result = await service.GetByIdAsync(Guid.NewGuid(), userId);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetById_ReturnsNullForOtherUserGoal()
    {
        var (db, userId) = CreateTestContext(nameof(GetById_ReturnsNullForOtherUserGoal));
        var otherUser = new User { Id = Guid.NewGuid(), Username = "other", PasswordHash = "hash" };
        db.Users.Add(otherUser);
        db.SaveChanges();

        var service = new GoalService(db);
        var request = new CreateGoalRequest("Other's Goal", DateTime.UtcNow.AddDays(1));
        var created = await service.CreateAsync(request, otherUser.Id);

        var found = await service.GetByIdAsync(created.Id, userId);

        Assert.Null(found);
    }

    [Fact]
    public async Task UpdateGoal_ModifiesProperties()
    {
        var (db, userId) = CreateTestContext(nameof(UpdateGoal_ModifiesProperties));
        var service = new GoalService(db);
        var createRequest = new CreateGoalRequest(
            Title: "Original Title",
            TargetDate: DateTime.UtcNow.AddDays(1),
            ProgressPercentage: 10,
            IsArchived: false
        );
        var created = await service.CreateAsync(createRequest, userId);

        var updateRequest = new UpdateGoalRequest(
            Title: "Updated Title",
            TargetDate: DateTime.UtcNow.AddDays(2),
            ProgressPercentage: 90,
            IsArchived: true
        );

        var updated = await service.UpdateAsync(created.Id, updateRequest, userId);

        Assert.NotNull(updated);
        Assert.Equal(created.Id, updated.Id);
        Assert.Equal("Updated Title", updated.Title);
        Assert.Equal(updateRequest.TargetDate, updated.TargetDate);
        Assert.Equal(90, updated.ProgressPercentage);
        Assert.True(updated.IsArchived);
    }

    [Fact]
    public async Task UpdateGoal_PreservesUnchangedProperties()
    {
        var (db, userId) = CreateTestContext(nameof(UpdateGoal_PreservesUnchangedProperties));
        var service = new GoalService(db);
        var targetDate = DateTime.UtcNow.AddDays(1);
        var createRequest = new CreateGoalRequest(
            Title: "Keep Title",
            TargetDate: targetDate,
            ProgressPercentage: 50,
            IsArchived: false
        );
        var created = await service.CreateAsync(createRequest, userId);

        var updateRequest = new UpdateGoalRequest(
            Title: null,
            TargetDate: null,
            ProgressPercentage: null,
            IsArchived: null
        );

        var updated = await service.UpdateAsync(created.Id, updateRequest, userId);

        Assert.NotNull(updated);
        Assert.Equal("Keep Title", updated.Title);
        Assert.Equal(targetDate, updated.TargetDate);
        Assert.Equal(50, updated.ProgressPercentage);
        Assert.False(updated.IsArchived);
    }

    [Fact]
    public async Task UpdateGoal_ReturnsNullForNonExistentId()
    {
        var (db, userId) = CreateTestContext(nameof(UpdateGoal_ReturnsNullForNonExistentId));
        var service = new GoalService(db);
        var updateRequest = new UpdateGoalRequest("New", DateTime.UtcNow.AddDays(1), 100, true);

        var result = await service.UpdateAsync(Guid.NewGuid(), updateRequest, userId);

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateGoal_ThrowsWhenTitleIsWhitespace()
    {
        var (db, userId) = CreateTestContext(nameof(UpdateGoal_ThrowsWhenTitleIsWhitespace));
        var service = new GoalService(db);
        var created = await service.CreateAsync(new CreateGoalRequest("Title", DateTime.UtcNow.AddDays(1)), userId);
        var updateRequest = new UpdateGoalRequest("   ", null, null, null);

        await Assert.ThrowsAsync<ArgumentException>(() => service.UpdateAsync(created.Id, updateRequest, userId));
    }

    [Fact]
    public async Task UpdateGoal_ThrowsWhenProgressPercentageLessThanZero()
    {
        var (db, userId) = CreateTestContext(nameof(UpdateGoal_ThrowsWhenProgressPercentageLessThanZero));
        var service = new GoalService(db);
        var created = await service.CreateAsync(new CreateGoalRequest("Title", DateTime.UtcNow.AddDays(1)), userId);
        var updateRequest = new UpdateGoalRequest(null, null, -1, null);

        await Assert.ThrowsAsync<ArgumentException>(() => service.UpdateAsync(created.Id, updateRequest, userId));
    }

    [Fact]
    public async Task UpdateGoal_ThrowsWhenProgressPercentageGreaterThan100()
    {
        var (db, userId) = CreateTestContext(nameof(UpdateGoal_ThrowsWhenProgressPercentageGreaterThan100));
        var service = new GoalService(db);
        var created = await service.CreateAsync(new CreateGoalRequest("Title", DateTime.UtcNow.AddDays(1)), userId);
        var updateRequest = new UpdateGoalRequest(null, null, 150, null);

        await Assert.ThrowsAsync<ArgumentException>(() => service.UpdateAsync(created.Id, updateRequest, userId));
    }

    [Fact]
    public async Task DeleteGoal_RemovesGoal()
    {
        var (db, userId) = CreateTestContext(nameof(DeleteGoal_RemovesGoal));
        var service = new GoalService(db);
        var created = await service.CreateAsync(new CreateGoalRequest("To Delete", DateTime.UtcNow.AddDays(1)), userId);
        Assert.Single(await service.GetAllAsync(userId));

        var result = await service.DeleteAsync(created.Id, userId);

        Assert.True(result);
        Assert.Empty(await service.GetAllAsync(userId));
        Assert.Null(await service.GetByIdAsync(created.Id, userId));
    }

    [Fact]
    public async Task DeleteGoal_ReturnsFalseForNonExistentId()
    {
        var (db, userId) = CreateTestContext(nameof(DeleteGoal_ReturnsFalseForNonExistentId));
        var service = new GoalService(db);

        var result = await service.DeleteAsync(Guid.NewGuid(), userId);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteGoal_ReturnsFalseForOtherUserGoal()
    {
        var (db, userId) = CreateTestContext(nameof(DeleteGoal_ReturnsFalseForOtherUserGoal));
        var otherUser = new User { Id = Guid.NewGuid(), Username = "other2", PasswordHash = "hash" };
        db.Users.Add(otherUser);
        db.SaveChanges();

        var service = new GoalService(db);
        var created = await service.CreateAsync(new CreateGoalRequest("Other's Goal", DateTime.UtcNow.AddDays(1)), otherUser.Id);

        var result = await service.DeleteAsync(created.Id, userId);

        Assert.False(result);
        Assert.Single(await service.GetAllAsync(otherUser.Id));
    }
}
