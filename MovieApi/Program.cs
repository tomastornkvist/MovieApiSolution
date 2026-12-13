using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Identity;
using MovieApi.Endpoints;
using MovieApi.Repositories;
using MovieApi.Models;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IMovieRepository, MovieRepository>();
builder.Services.AddScoped<UserRepository>();

builder.Services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();

builder.Services.AddHealthChecks().AddCheck("self", () => HealthCheckResult.Healthy());

// Initiate session storage.
builder.Services.AddDistributedMemoryCache();

// Register session management.
builder.Services.AddSession(options =>
{
    options.Cookie.Name = "MovieApi.Session";
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    options.IdleTimeout = TimeSpan.FromMinutes(20);
});

WebApplication app = builder.Build();

// Activate session middleware, so endpoints can use session information.
app.UseRouting();
app.UseSession();

app.MapHealthChecks("/health");

app.MapMovieEndpoints();
app.MapUserEndpoints();
app.MapAuthEndpoints();

app.Run();

public partial class Program { }
