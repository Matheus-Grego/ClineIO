namespace ClineIO.Application.Models;

public record LoginViewModel(string Token, DateTime ExpiresAt, Guid UserId, string Email, string Role);
