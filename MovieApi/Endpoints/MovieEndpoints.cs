namespace MovieApi.Endpoints;

using MovieApi.Models;
using MovieApi.Repositories;

public static class MovieEndpoints
{
    public static void MapMovieEndpoints(this WebApplication app)
    {
        var movieEndpoints = app.MapGroup("/api/movies");

        movieEndpoints.MapGet("", async (MovieRepository repository) =>
        {
            List<Movie> movies = await repository.GetMoviesAsync();
            return Results.Ok(movies);
        });

        movieEndpoints.MapGet("/{Id}", async (string Id, MovieRepository repository) =>
        {
            if (!int.TryParse(Id, out int id))
            {
                return Results.BadRequest(new
                {
                    message = $"{Id}: Invalid data for ID. It must be a number."
                });
            }

            if (id <= 0)
            {
                return Results.BadRequest(new
                {
                    message = "ID must be greater than 0."
                });
            }

            Movie? movie = await repository.GetMovieAsync(id);

            if (movie is null)
            {
                return Results.NotFound(new
                {
                    message = $"Movie id: {id} not found."
                });
            }
            return Results.Ok(movie);
        });
    }
}