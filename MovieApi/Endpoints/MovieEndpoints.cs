namespace MovieApi.Endpoints;

using MovieApi.Models;
using MovieApi.Repositories;
using MovieApi.DTOs;

public static class MovieEndpoints
{
    public static void MapMovieEndpoints(this WebApplication app)
    {
        var movieEndpoints = app.MapGroup("/api/movies");

        //////////////////////////////////////////////////////////////////////////////////
        /// GET endpoints
        ///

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

        //////////////////////////////////////////////////////////////////////////////////
        /// POST endpoint
        ///

        movieEndpoints.MapPost("", async (MovieDto data, MovieRepository repository) =>
        {
            if (string.IsNullOrWhiteSpace(data.Title) ||
                string.IsNullOrWhiteSpace(data.Director) ||
                data.ReleaseYear < 1888)
            {
                return Results.BadRequest(new
                {
                    message = "Invalid movie data"
                });
            }

            Movie movie = await repository.CreateMovieAsync(data);

            return Results.Created($"/api/movies/{movie.Id}", movie);
        });

        //////////////////////////////////////////////////////////////////////////////////
        /// POST endpoint
        ///

        movieEndpoints.MapDelete("/{Id}", async (string Id, MovieRepository repository) =>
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

            if (!await repository.DeleteMovieAsync(id))
            {
                return Results.NotFound(new
                {
                    message = $"Movie {id} not found."
                });
            }

            return Results.NoContent();
        });

        //////////////////////////////////////////////////////////////////////////////////
        /// PUT endpoint
        ///

        movieEndpoints.MapPut("/{Id}", async (string Id, MovieDto data, MovieRepository repository) =>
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

            if (string.IsNullOrWhiteSpace(data.Title) ||
                string.IsNullOrWhiteSpace(data.Director) ||
                data.ReleaseYear < 1888)
            {
                return Results.BadRequest(new
                {
                    message = "Invalid movie data"
                });
            }

            Movie? movie = await repository.UpdateMovieAsync(id, data);

            if (movie is null)
                return Results.NotFound();

            return Results.Ok(movie);
        });

        //////////////////////////////////////////////////////////////////////////////////
        /// PATCH endpoint
        ///

        movieEndpoints.MapPatch("/{Id}", async (string Id, PatchMovieDto data, MovieRepository repository) =>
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

            if ((data.Title is not null && string.IsNullOrWhiteSpace(data.Title)) ||
                (data.Director is not null && string.IsNullOrWhiteSpace(data.Director)) ||
                (data.ReleaseYear is not null && data.ReleaseYear < 1888))
            {
                return Results.BadRequest(new
                {
                    message = "Invalid movie data"
                });
            }

            Movie? movie = await repository.PatchMovieAsync(id, data);

            if (movie is null)
                return Results.NotFound();

            return Results.Ok(movie);
        });
    }
}