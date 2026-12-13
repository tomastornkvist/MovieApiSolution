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
}