namespace MovieApi.Endpoints;

using MovieApi.Models;
using MovieApi.Repositories;
using MovieApi.DTOs;
using Microsoft.AspNetCore.Identity;
using MySqlConnector;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this WebApplication app)
    {
        var userEndpoints = app.MapGroup("/api/users");

        //////////////////////////////////////////////////////////////////////////////////
        /// POST function
        ///

        userEndpoints.MapPost("", async (
            CreateUserDto data,
            UserRepository repository,
            IPasswordHasher<User> passwordHasher) =>
        {
            if (string.IsNullOrWhiteSpace(data.Username) ||
                data.Username.Length < 3 ||
                data.Username.Length > 50 ||
                string.IsNullOrWhiteSpace(data.Password) ||
                data.Password.Length < 10 ||
                data.Password.Length > 128)
            {
                return Results.BadRequest(new
                {
                    message = "Invalid registration data."
                });
            }

            string username = data.Username.Trim();

            // First parameter is temporary user object for hashing.
            string passwordHash = passwordHasher.HashPassword(new(0, username, ""), data.Password);

            try
            {
                User user = await repository.CreateUserAsync(username, passwordHash);
                return Results.Created(
                    $"/api/users/{user.Id}",
                    new UserResponseDto(user.Id, user.UserName));
                // return Results.Json(
                //     new UserResponseDto(user.Id, user.UserName),
                //     statusCode: StatusCodes.Status201Created);
            }
            catch (MySqlException e) when (e.Number == 1062)
            {
                return Results.Conflict(new
                {
                    message = "Username is already taken."
                });
            }
        });
    }
}
