namespace MovieApi.Endpoints;

using MovieApi.Models;
using MovieApi.Repositories;
using MovieApi.DTOs;

public static class MovieEndpoints
{
    public static void MapMovieEndpoints(this WebApplication app)
    {
        var movieEndpoints = app.MapGroup("/api/movies");

        movieEndpoints.MapGet("", GetMoviesAsync);
        movieEndpoints.MapGet("/{Id}", GetMovieByIdAsync);
        movieEndpoints.MapPost("", CreateMovieAsync);
        movieEndpoints.MapDelete("/{Id}", DeleteMovieAsync);
        movieEndpoints.MapPut("/{Id}", UpdateMovieAsync);
        movieEndpoints.MapPatch("/{Id}", PatchMovieAsync);
    }

    //////////////////////////////////////////////////////////////////////////////////
    /// GET endpoint functions
    ///

    public static async Task<IResult> GetMoviesAsync(IMovieRepository repository)
    {
        List<Movie> movies = await repository.GetMoviesAsync();
        return Results.Ok(movies);
    }

    public static async Task<IResult> GetMovieByIdAsync(string Id, IMovieRepository repository)
    {
        if (!int.TryParse(Id, out int id))
            return Results.BadRequest(new { message = $"{Id}: Invalid data for ID. It must be a number." });

        if (id <= 0)
            return Results.BadRequest(new { message = "ID must be greater than 0." });

        Movie? movie = await repository.GetMovieAsync(id);

        if (movie is null)
            return Results.NotFound(new { message = "Movie not found." });

        return Results.Ok(movie);
    }

    //////////////////////////////////////////////////////////////////////////////////
    /// POST endpoint function
    ///

    public static async Task<IResult> CreateMovieAsync(CreateMovieDto data, IMovieRepository repository)
    {
        if (string.IsNullOrWhiteSpace(data.Title) ||
            string.IsNullOrWhiteSpace(data.Director) ||
            data.ReleaseYear < 1888)
        {
            return Results.BadRequest(new { message = "Invalid movie data" });
        }

        Movie movie = await repository.CreateMovieAsync(data);

        return Results.Created($"/api/movies/{movie.Id}", movie);
    }

    //////////////////////////////////////////////////////////////////////////////////
    /// DELETE endpoint function
    ///

    public static async Task<IResult> DeleteMovieAsync(string Id, IMovieRepository repository)
    {
        if (!int.TryParse(Id, out int id))
            return Results.BadRequest(new { message = $"{Id}: Invalid data for ID. It must be a number." });

        if (id <= 0)
            return Results.BadRequest(new { message = "ID must be greater than 0." });

        if (!await repository.DeleteMovieAsync(id))
            return Results.NotFound(new { message = $"Movie {id} not found." });

        return Results.NoContent();
    }

    //////////////////////////////////////////////////////////////////////////////////
    /// PUT endpoint function
    ///

    public static async Task<IResult> UpdateMovieAsync(string Id, UpdateMovieDto data, IMovieRepository repository)
    {
        if (!int.TryParse(Id, out int id))
            return Results.BadRequest(new { message = $"{Id}: Invalid data for ID. It must be a number." });

        if (id <= 0)
            return Results.BadRequest(new { message = "ID must be greater than 0." });

        if (string.IsNullOrWhiteSpace(data.Title) ||
            string.IsNullOrWhiteSpace(data.Director) ||
            data.ReleaseYear < 1888)
        {
            return Results.BadRequest(new { message = "Invalid movie data" });
        }

        Movie? movie = await repository.UpdateMovieAsync(id, data);

        if (movie is null)
            return Results.NotFound();

        return Results.Ok(movie);
    }

    //////////////////////////////////////////////////////////////////////////////////
    /// PATCH endpoint function
    ///

    public static async Task<IResult> PatchMovieAsync(string Id, PatchMovieDto data, IMovieRepository repository)
    {
        if (!int.TryParse(Id, out int id))
            return Results.BadRequest(new { message = $"{Id}: Invalid data for ID. It must be a number." });

        if (id <= 0)
            return Results.BadRequest(new { message = "ID must be greater than 0." });

        if ((data.Title is not null && string.IsNullOrWhiteSpace(data.Title)) ||
            (data.Director is not null && string.IsNullOrWhiteSpace(data.Director)) ||
            (data.ReleaseYear is not null && data.ReleaseYear < 1888))
        {
            return Results.BadRequest(new { message = "Invalid movie data" });
        }

        Movie? movie = await repository.PatchMovieAsync(id, data);

        if (movie is null)
            return Results.NotFound();

        return Results.Ok(movie);
    }
}