namespace MovieApi.Repositories;

using MovieApi.Models;
using MySqlConnector;

public class UserRepository
{
    private readonly string _connectionString;

    public UserRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("MovieDatabase")
            ?? throw new InvalidOperationException("Missing database connection string.");
    }
}