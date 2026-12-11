namespace MovieApi.Endpoints;

using MovieApi.Models;
using MovieApi.Repositories;
using MovieApi.DTOs;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this WebApplication app)
    {
        var UserEndpoints = app.MapGroup("/api/users");
    }
}
