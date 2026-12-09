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

    public async Task<List<Movie>> GetMoviesAsync()
    {
        List<Movie> movies = [];

        await using MySqlConnection connection = new(_connectionString);
        await connection.OpenAsync();

        await using MySqlCommand command = new("SELECT Id, title, director, release_year FROM movies", connection);

        using MySqlDataReader reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            Movie movie = new(
                reader.GetInt32("Id"),
                reader.GetString("title"),
                reader.GetString("director"),
                reader.GetInt32("release_year")
                );
            movies.Add(movie);
        }

        return movies;
    }
}