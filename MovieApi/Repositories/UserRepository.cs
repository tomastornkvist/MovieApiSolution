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

    //////////////////////////////////////////////////////////////////////////////////
    /// SELECT functions
    ///

    private User ReadUser(MySqlDataReader reader)
    {
        return new
            (
                reader.GetInt32("id"),
                reader.GetString("username"),
                reader.GetString("password_hash")
            );
    }

    public async Task<User?> GetUserByUsernameAsync(string username)
    {
        await using MySqlConnection connection = new(_connectionString);
        await connection.OpenAsync();

        await using MySqlCommand command = new(
            "SELECT id, username, password_hash FROM users WHERE username = @username",
            connection);
        command.Parameters.AddWithValue("@username", username);
        await command.PrepareAsync();

        await using MySqlDataReader reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
            return ReadUser(reader);

        return null;
    }

    public async Task<User?> GetUserByIdAsync(int id)
    {
        await using MySqlConnection connection = new(_connectionString);
        await connection.OpenAsync();

        await using MySqlCommand command = new(
            "SELECT id, username, password_hash FROM users WHERE id = @id",
            connection);
        command.Parameters.AddWithValue("@id", id);
        await command.PrepareAsync();

        await using MySqlDataReader reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
            return ReadUser(reader);

        return null;
    }

    //////////////////////////////////////////////////////////////////////////////////
    /// INSERT function
    ///

    public async Task<User> CreateUserAsync(string username, string passwordHash)
    {
        await using MySqlConnection connection = new(_connectionString);
        await connection.OpenAsync();

        await using MySqlCommand command = new(
            "INSERT INTO users (username, password_hash) VALUES (@username, @passwordHash)",
            connection);
        command.Parameters.AddWithValue("@username", username);
        command.Parameters.AddWithValue("@passwordHash", passwordHash);
        await command.PrepareAsync();

        await command.ExecuteNonQueryAsync();

        int id = checked((int)command.LastInsertedId);

        return new User(id, username, passwordHash);
    }
}