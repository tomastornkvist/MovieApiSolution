namespace MovieApi.Models;

public record User(int Id, string UserName, string PassworsHash, DateTime CreatedAt);
