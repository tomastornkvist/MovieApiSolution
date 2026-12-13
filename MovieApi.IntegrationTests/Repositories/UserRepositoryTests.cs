namespace MovieApi.IntegrationTests.Repositories;

using Microsoft.AspNetCore.Identity;
using MovieApi.IntegrationTests.Infrastructure;
using MovieApi.Models;
using MovieApi.Repositories;
using MySqlConnector;

public class UserRepositoryTests : DatabaseTestBase
{
    [Fact]
    public async Task CreateUser_ShouldRejectDuplicateUsername()
    {
        // Arrange
        UserRepository repository = new(Database.CreateConfiguration());
        PasswordHasher<User> hasher = new();
        User user = new(0, "student1", "");
        string hash = hasher.HashPassword(user, "TestPassword123!");

        await repository.CreateUserAsync(user.UserName, hash);

        // Act and Assert
        MySqlException exception = await Assert.ThrowsAsync<MySqlException>(
            () => repository.CreateUserAsync(user.UserName, hash));

        Assert.Equal(1062, exception.Number);
    }
}