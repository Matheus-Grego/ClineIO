using ClineIO.Core.Entities;

namespace ClineIO.Core.Repositories;

public interface IUserRepository
{
    Task<User?> GetByEmail(string email);
    Task<bool> EmailExists(string email, Guid? ignoreUserId = null);
}
