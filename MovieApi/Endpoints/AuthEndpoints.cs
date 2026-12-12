using Microsoft.AspNetCore.Identity;
using MovieApi.DTOs;
using MovieApi.Models;
using MovieApi.Repositories;

namespace MovieApi.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        var authEndpoints = app.MapGroup("/api/auth");

        // Login endpoint.
        authEndpoints.MapPost("/login", async (
            LoginDto data,
            UserRepository repository,
            IPasswordHasher<User> passwordHasher,
            HttpContext context) =>
        {
            // Check parameters.
            if (string.IsNullOrWhiteSpace(data.Username) || string.IsNullOrWhiteSpace(data.Password))
            {
                return Results.BadRequest(new
                {
                    message = "Username and password are required."
                });
            }

            // Get user from database.
            User? user = await repository.GetUserByUsernameAsync(data.Username.Trim());

            // Return 401 if user wasn't found.
            if (user is null)
                return Results.Unauthorized();

            // Verify password.
            PasswordVerificationResult result = passwordHasher.VerifyHashedPassword(
                user!, user!.PassworsHash, data.Password);

            // Return 401 if password was invalid.
            if (result == PasswordVerificationResult.Failed)
                return Results.Unauthorized();

            // Begin session.
            await context.Session.LoadAsync();
            context.Session.SetInt32("UserId", user.Id);
            await context.Session.CommitAsync();

            // Return 200.
            return Results.Ok(new
            {
                message = "Login successful.",
                user = new UserResponseDto(user.Id, user.UserName)
            });
        });

        // Check login endpoint.
        authEndpoints.MapGet("/login", async (
            HttpContext context,
            UserRepository repository) =>
        {
            // Load session.
            await context.Session.LoadAsync();
            int? userId = context.Session.GetInt32("UserId");

            if (userId is null)
                return Results.Unauthorized();

            // Check if the user is in the database.
            User? user = await repository.GetUserByIdAsync(userId.Value);

            if (user is null)
            {
                context.Session.Clear();
                await context.Session.CommitAsync();
                return Results.Unauthorized();
            }

            return Results.Ok(new
            {
                authenticated = true,
                user = new UserResponseDto(user.Id, user.UserName)
            });
        });

        // Delete login session.
        authEndpoints.MapDelete("/login", async (HttpContext context) =>
        {
            await context.Session.LoadAsync();
            context.Session.Clear();
            await context.Session.CommitAsync();
            context.Response.Cookies.Delete("MovieApi.Session");
            return Results.NoContent();
        });
    }
}