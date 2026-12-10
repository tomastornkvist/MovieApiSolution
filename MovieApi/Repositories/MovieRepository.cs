namespace MovieApi.Repositories;

using MySqlConnector;
using MovieApi.Models;
using MovieApi.DTOs;

public class MovieRepository
{
    private readonly string _connectionString;

    public MovieRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("MovieDatabase")
        ?? throw new InvalidOperationException("Missing connection string.");
    }

    //////////////////////////////////////////////////////////////////////////////////
    /// SELECT functions
    ///

    private Movie ReadMovie(MySqlDataReader reader)
    {
        return new
            (
                reader.GetInt32("id"),
                reader.GetString("title"),
                reader.GetString("director"),
                reader.GetInt32("release_year")
            );
    }

    public async Task<List<Movie>> GetMoviesAsync()
    {
        List<Movie> movies = [];

        await using MySqlConnection connection = new(_connectionString);
        await connection.OpenAsync();

        await using MySqlCommand command = new("SELECT id, title, director, release_year FROM movies", connection);

        using MySqlDataReader reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
            movies.Add(ReadMovie(reader));

        return movies;
    }

    public async Task<Movie?> GetMovieAsync(int id)
    {
        await using MySqlConnection connection = new(_connectionString);
        await connection.OpenAsync();

        await using MySqlCommand command = new(
            "SELECT id, title, director, release_year FROM movies WHERE id = @id",
            connection);
        command.Parameters.AddWithValue("@id", id);

        await using var reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
            return ReadMovie(reader);

        return null;
    }

    //////////////////////////////////////////////////////////////////////////////////
    /// INSERT function
    ///

    public async Task<Movie> CreateMovieAsync(CreateMovieDto data)
    {
        await using MySqlConnection connection = new(_connectionString);
        await connection.OpenAsync();

        await using MySqlCommand command = new(
            "INSERT INTO movies (title, director, release_year) VALUES (@title, @director, @year)",
            connection);
        command.Parameters.AddWithValue("@title", data.Title);
        command.Parameters.AddWithValue("@director", data.Director);
        command.Parameters.AddWithValue("@year", data.ReleaseYear);

        await command.ExecuteNonQueryAsync();

        int id = checked((int)command.LastInsertedId);

        return new Movie(id, data.Title, data.Director, data.ReleaseYear);
    }

    //////////////////////////////////////////////////////////////////////////////////
    /// DELETE function
    ///

    public async Task<bool> DeleteMovieAsync(int id)
    {
        await using MySqlConnection connection = new(_connectionString);
        await connection.OpenAsync();

        await using MySqlCommand command = new("DELETE FROM movies WHERE id = @id", connection);
        command.Parameters.AddWithValue("@id", id);

        int affectedRows = await command.ExecuteNonQueryAsync();

        return affectedRows > 0;
    }
}