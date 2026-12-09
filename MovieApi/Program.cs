var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hej världen!");

app.MapGet("/api/health/db", async(IConfiguration configuration, ILogger<Program> logger) =>
{

});

app.Run();
