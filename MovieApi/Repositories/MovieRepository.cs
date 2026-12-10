namespace MovieApi.Repositories;

using MovieApi.Models;
using MySqlConnector;

public class MovieRepository
{
    private readonly string _connectionString;

    public MovieRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("MovieDatabase")
        ?? throw new InvalidOperationException("Missing connection string.");
    }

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
}