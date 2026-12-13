namespace MovieApi.IntegrationTests.Endpoints;

using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using MovieApi.DTOs;
using MovieApi.IntegrationTests.Infrastructure;
using MovieApi.Models;
using MySqlConnector;

public class UserEndpointsTests : DatabaseTestBase
{
    [Fact]
    public async Task Register_ShouldStorePasswordHashAndReturnSafeResponse()
    {
        // Arrange
        using MovieApiFactory factory = new(Database);
        using HttpClient client = factory.CreateClient();
        const string password = "TestPassword123!";
        CreateUserDto data = new("student1", password);

        // Act
        using HttpResponseMessage response = await client.PostAsJsonAsync("/api/users", data);

        // Assert - check the HTTP response
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        JsonElement body = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("student1", body.GetProperty("username").GetString());
        Assert.False(body.TryGetProperty("password", out _));
        Assert.False(body.TryGetProperty("passwordHash", out _));
        Assert.Equal(2, body.EnumerateObject().Count());
        int id = body.GetProperty("id").GetInt32();

        // Assert - read the stored row from the database
        await using MySqlConnection connection = new(Database.ConnectionString);
        await connection.OpenAsync();
        await using MySqlCommand command = new("SELECT password_hash FROM users WHERE id = @id", connection);
        command.Parameters.AddWithValue("@id", id);
        await command.PrepareAsync();

        object? stored = await command.ExecuteScalarAsync();
        string hash = Assert.IsType<string>(stored);
        Assert.NotEqual(password, hash);

        PasswordHasher<User> hasher = new();
        User user = new(id, "student1", hash);
        PasswordVerificationResult verification = hasher.VerifyHashedPassword(user, hash, password);
        Assert.NotEqual(PasswordVerificationResult.Failed, verification);
    }

    [Fact]
    public async Task Register_ShouldReturnConflict_WhenUsernameAlreadyExists()
    {
        // Arrange
        using MovieApiFactory factory = new(Database);
        using HttpClient client = factory.CreateClient();
        CreateUserDto data = new("student1", "TestPassword123!");

        using HttpResponseMessage firstResponse = await client.PostAsJsonAsync("/api/users", data);
        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);

        // Act
        using HttpResponseMessage secondResponse = await client.PostAsJsonAsync("/api/users", data);
        Assert.Equal(HttpStatusCode.Conflict, secondResponse.StatusCode);
    }

    [Fact]
    public async Task Login_ShouldReturnUnauthorized_WithWrongPassword()
    {
        // Arrange
        using MovieApiFactory factory = new(Database);
        using HttpClient client = factory.CreateClient();
        CreateUserDto createDto = new("student1", "TestPassword123!");
        LoginDto loginDto = new("student1", "WrongPassword");

        using HttpResponseMessage createdResponse = await client.PostAsJsonAsync("/api/users", createDto);
        Assert.Equal(HttpStatusCode.Created, createdResponse.StatusCode);

        // Act and Assert
        using HttpResponseMessage loginResponse = await client.PostAsJsonAsync("/api/auth/login", loginDto);
        Assert.Equal(HttpStatusCode.Unauthorized, loginResponse.StatusCode);

        using HttpResponseMessage checkLoginResponse = await client.GetAsync("/api/auth/login");
        Assert.Equal(HttpStatusCode.Unauthorized, checkLoginResponse.StatusCode);
    }

    [Fact]
    public async Task Register_ShouldReturnBadRequest_WhenPasswordTooShort()
    {
        // Arrange
        using MovieApiFactory factory = new(Database);
        using HttpClient client = factory.CreateClient();
        CreateUserDto data = new("student1", "Password");

        // Act
        HttpResponseMessage response = await client.PostAsJsonAsync("/api/users", data);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        await using MySqlConnection connection = new(Database.ConnectionString);
        await connection.OpenAsync();
        await using MySqlCommand command = new(
            "SELECT id, username, password_hash, created_at FROM users WHERE username = @username",
            connection);
        command.Parameters.AddWithValue("@username", data.Username);
        await command.PrepareAsync();
        await using MySqlDataReader reader = await command.ExecuteReaderAsync();

        Assert.False(await reader.ReadAsync());
    }
}
