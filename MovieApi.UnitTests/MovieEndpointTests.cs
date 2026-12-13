using Microsoft.AspNetCore.Http;
using MovieApi.DTOs;
using MovieApi.Endpoints;
using MovieApi.Models;
using MovieApi.Repositories;
using NSubstitute;
using Xunit;

namespace MovieApi.UnitTests.Endpoints;

public class MovieEndpointsTests
{
    [Fact]
    public async Task GetMovieById_ReturnsOk_WhenMovieExists()
    {
        // Arrange
        var repository = Substitute.For<IMovieRepository>();
        var movie = new Movie(1, "Interstellar", "Christopher Nolan", 2014);

        repository.GetMovieAsync(1).Returns(Task.FromResult<Movie?>(movie));

        // Act
        IResult result = await MovieEndpoints.GetMovieByIdAsync("1", repository);

        // Assert
        var status = Assert.IsAssignableFrom<IStatusCodeHttpResult>(result);
        Assert.Equal(StatusCodes.Status200OK, status.StatusCode);

        var body = Assert.IsAssignableFrom<IValueHttpResult>(result);
        Assert.Equal(movie, Assert.IsType<Movie>(body.Value));
    }

    [Fact]
    public async Task GetMovieById_ReturnsNotFound_WhenMovieDoesNotExist()
    {
        // Arrange
        var repository = Substitute.For<IMovieRepository>();
        repository.GetMovieAsync(99).Returns(Task.FromResult<Movie?>(null));

        // Act
        IResult result = await MovieEndpoints.GetMovieByIdAsync("99", repository);

        // Assert
        var status = Assert.IsAssignableFrom<IStatusCodeHttpResult>(result);
        Assert.Equal(StatusCodes.Status404NotFound, status.StatusCode);

        await repository.Received(1).GetMovieAsync(99);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("-100")]
    public async Task GetMovieById_ReturnsBadRequest_WhenIdIsInvalid(string id)
    {
        // Arrange
        var repository = Substitute.For<IMovieRepository>();

        // Act
        IResult result = await MovieEndpoints.GetMovieByIdAsync(id, repository);

        // Assert
        var status = Assert.IsAssignableFrom<IStatusCodeHttpResult>(result);
        Assert.Equal(StatusCodes.Status400BadRequest, status.StatusCode);

        await repository.DidNotReceive().GetMovieAsync(Arg.Any<int>());
    }

    [Fact]
    public async Task CreateMovie_ReturnsCreated_WhenDataIsValid()
    {
        // Arrange
        var repository = Substitute.For<IMovieRepository>();
        var data = new CreateMovieDto("Inception", "Christopher Nolan", 2010);
        var movie = new Movie(10, "Inception", "Christopher Nolan", 2010);

        repository.CreateMovieAsync(data).Returns(Task.FromResult(movie));

        // Act
        IResult result = await MovieEndpoints.CreateMovieAsync(data, repository);

        // Assert
        var status = Assert.IsAssignableFrom<IStatusCodeHttpResult>(result);
        Assert.Equal(StatusCodes.Status201Created, status.StatusCode);

        var body = Assert.IsAssignableFrom<IValueHttpResult>(result);
        Assert.Equal(movie, Assert.IsType<Movie>(body.Value));

        await repository.Received(1).CreateMovieAsync(data);
    }

    [Theory]
    [InlineData("", "Christopher Nolan", 2010)]
    [InlineData("Inception", " ", 2010)]
    [InlineData("Inception", "Christopher Nolan", 1887)]
    public async Task CreateMovie_ReturnsBadRequest_WhenDataIsInvalid(
        string title, string director, int releaseYear)
    {
        // Arrange
        var repository = Substitute.For<IMovieRepository>();
        var data = new CreateMovieDto(title, director, releaseYear);

        // Act
        IResult result = await MovieEndpoints.CreateMovieAsync(data, repository);

        // Assert
        var status = Assert.IsAssignableFrom<IStatusCodeHttpResult>(result);
        Assert.Equal(StatusCodes.Status400BadRequest, status.StatusCode);

        await repository.DidNotReceive().CreateMovieAsync(Arg.Any<CreateMovieDto>());
    }
}
