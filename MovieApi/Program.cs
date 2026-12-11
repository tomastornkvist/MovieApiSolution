using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Identity;
using MovieApi.Endpoints;
using MovieApi.Repositories;
using MySqlConnector;
using MovieApi.Models;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<MovieRepository>();
builder.Services.AddScoped<UserRepository>();

builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();

builder.Services.AddHealthChecks().AddCheck("self", () => HealthCheckResult.Healthy());

WebApplication app = builder.Build();

app.MapHealthChecks("/health");
// app.MapGet("/health", () => Results.Ok(new { status = "Healthy" }));

app.MapGet("/", () => "Welcome to Movie API!");

app.MapGet("/api/health/db", async (IConfiguration configuration, ILogger<Program> logger) =>
{
    string connectionString = configuration.GetConnectionString("MovieDatabase")
    ?? throw new InvalidOperationException("Missing connection string.");

    try
    {
        await using MySqlConnection connection = new(connectionString);
        await connection.OpenAsync();

        await using MySqlCommand command = new("SELECT 1", connection);
        object? result = await command.ExecuteScalarAsync();

        return Results.Ok(new
        {
            message = "Database connection successful",
            result
        });
    }
    catch (MySqlException e)
    {
        logger.LogError(e, "Database connection failed.");
        return Results.Problem(title: "Database unavailable", statusCode: 503);
    }
});

app.MapMovieEndpoints();

app.Run();
