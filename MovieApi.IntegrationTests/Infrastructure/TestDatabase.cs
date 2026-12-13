namespace MovieApi.IntegrationTests.Infrastructure;

using Microsoft.Extensions.Configuration;
using MySqlConnector;

public class TestDatabase
{
    public string ConnectionString { get; }

    public TestDatabase()
    {
        ConnectionString = Environment.GetEnvironmentVariable("MOVIE_API_TEST_CONNECTION_STRING")
        ?? throw new InvalidOperationException("Missing test database connection string.");

        MySqlConnectionStringBuilder settings = new(ConnectionString);

        if (settings.Database != "movie_api_test" || settings.UserID != "movie_test_user")
            throw new InvalidOperationException("Integration tests must use movie_api_tests and movie_test_user");
    }

    public IConfiguration CreateConfiguration()
    {
        return new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["ConnectionStrings:MovieDatabase"] = ConnectionString
        }).Build();
    }

    public async Task ResetAsync()
    {
        await using MySqlConnection connection = new(ConnectionString);
        await connection.OpenAsync();

        await using MySqlCommand moviesCommand = new("DELETE FROM movies", connection);
        await moviesCommand.PrepareAsync();
        await moviesCommand.ExecuteNonQueryAsync();

        await using MySqlCommand usersCommand = new("DELETE FROM users", connection);
        await usersCommand.PrepareAsync();
        await usersCommand.ExecuteNonQueryAsync();
    }

    public async Task SeedMoviesAsync()
    {
        await using MySqlConnection connection = new(ConnectionString);
        await connection.OpenAsync();

        await using MySqlCommand command = new(
            "INSERT INTO movies (id, title, director, release_year) " +
            "VALUES (1, 'Interstellar', 'Christopher Nolan', 2014), " +
            "       (2, 'The Matrix', 'The Wachowskis', 1999)", connection);
        await command.PrepareAsync();
        await command.ExecuteNonQueryAsync();
    }
}