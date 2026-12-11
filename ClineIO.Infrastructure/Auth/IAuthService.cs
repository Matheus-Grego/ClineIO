namespace ClineIO.Infrastructure.Auth;

public interface IAuthService
{
    (string Token, DateTime ExpiresAt) GenerateToken(Guid userId, string email, string role);
}
