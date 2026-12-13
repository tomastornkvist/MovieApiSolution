namespace MovieApi.IntegrationTests.Repositories;

using MovieApi.DTOs;
using MovieApi.IntegrationTests.Infrastructure;
using MovieApi.Models;
using MovieApi.Repositories;

public class MovieRepositoryTests : DatabaseTestBase
{
    [Fact]
    public async Task CreateMovie_ShouldSaveMovieInDatabase()
    {
        // Arrange
        MovieRepository repository = new(Database.CreateConfiguration());
        CreateMovieDto data = new("Interstellar", "Christopher Nolan", 2014);

        // Act
        Movie movie = await repository.CreateMovieAsync(data);

        // Assert
        Assert.True(movie.Id > 0);
        Movie? savedMovie = await repository.GetMovieAsync(movie.Id);
        Assert.NotNull(savedMovie);
        Assert.Equal(movie.Id, savedMovie.Id);
        Assert.Equal(movie.Title, savedMovie.Title);
        Assert.Equal(movie.Director, savedMovie.Director);
        Assert.Equal(movie.ReleaseYear, savedMovie.ReleaseYear);
    }

    [Fact]
    public async Task GetMovies_ShouldReturnEmptyList_WhenDatabaseIsEmpty()
    {
        // Arrange
        MovieRepository repository = new(Database.CreateConfiguration());

        // Act
        List<Movie> movies = await repository.GetMoviesAsync();

        // Assert
        Assert.Empty(movies);
    }

    [Fact]
    public async Task GetMovies_ShouldReturnSeededMovies()
    {
        // Arrange
        await Database.SeedMoviesAsync();
        MovieRepository repository = new(Database.CreateConfiguration());

        // Act
        List<Movie> movies = await repository.GetMoviesAsync();

        // Assert
        Assert.Equal(2, movies.Count);
        Assert.Contains(new Movie(1, "Interstellar", "Christopher Nolan", 2014), movies);
        Assert.Contains(new Movie(2, "The Matrix", "The Wachowskis", 1999), movies);
    }

    [Fact]
    public async Task PatchMovie_ShouldOnlyChangeProvidedFields()
    {
        // Arrange
        await Database.SeedMoviesAsync();
        MovieRepository repository = new(Database.CreateConfiguration());
        PatchMovieDto data = new("New title", null, null);

        // Act
        Movie? result = await repository.PatchMovieAsync(1, data);

        // Assert
        Assert.NotNull(result);
        Movie? saved = await repository.GetMovieAsync(1);
        Assert.Equal(new Movie(1, "New title", "Christopher Nolan", 2014), saved);
    }

    [Fact]
    public async Task DeleteMovie_ShouldRemoveMovieFromDatabase()
    {
        // Arrange
        await Database.SeedMoviesAsync();
        MovieRepository repository = new(Database.CreateConfiguration());

        // Act
        bool deleted = await repository.DeleteMovieAsync(1);

        // Assert
        Assert.True(deleted);
        Assert.Null(await repository.GetMovieAsync(1));
        Assert.NotNull(await repository.GetMovieAsync(2));
    }

    [Fact]
    public async Task GetMovieAsync_ShouldReturnMovieWhenExists()
    {
        // Arrange
        await Database.SeedMoviesAsync();
        MovieRepository repository = new(Database.CreateConfiguration());

        // Act
        Movie? movie = await repository.GetMovieAsync(2);

        // Assert
        Assert.NotNull(movie);
        Assert.Equal(new Movie(2, "The Matrix", "The Wachowskis", 1999), movie);
    }

    [Fact]
    public async Task GetMovieAsync_ShouldReturnNullWhenMovieDoesntExist()
    {
        // Arrange
        await Database.SeedMoviesAsync();
        MovieRepository repository = new(Database.CreateConfiguration());

        // Act
        Movie? movie = await repository.GetMovieAsync(3);

        // Assert
        Assert.Null(movie);
    }

    [Fact]
    public async Task UpdateMovieAsync_ShouldUpdateAllColumns()
    {
        // Arrange
        await Database.SeedMoviesAsync();
        MovieRepository repository = new(Database.CreateConfiguration());
        UpdateMovieDto data = new("Outerstellar", "Unknown", 2027);

        // Act
        Movie? movie = await repository.UpdateMovieAsync(1, data);

        // Assert
        Assert.NotNull(movie);
        Assert.Equal(new Movie(1, data.Title, data.Director, data.ReleaseYear), movie);
    }

    [Fact]
    public async Task DeleteMovieAsync_ShouldReturnFalseWhenDoesntExist()
    {
        // Arrange
        await Database.SeedMoviesAsync();
        MovieRepository repository = new(Database.CreateConfiguration());

        // Act
        bool result = await repository.DeleteMovieAsync(3);

        // Assert
        Assert.False(result);
    }
}
