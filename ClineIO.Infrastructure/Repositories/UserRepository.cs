using ClineIO.Core.Entities;
using ClineIO.Core.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ClineIO.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly DbContextClineIO _context;

    public UserRepository(DbContextClineIO context)
    {
        _context = context;
    }

    public async Task<User?> GetByEmail(string email)
    {
        var normalized = User.NormalizeEmail(email);
        return await _context.Users.AsNoTracking()
            .Include(u => u.Role)
            .SingleOrDefaultAsync(u => u.Email == normalized && !u.IsDeleted);
    }

    public async Task<bool> EmailExists(string email, Guid? ignoreUserId = null)
    {
        var normalized = User.NormalizeEmail(email);
        return await _context.Users.AnyAsync(u =>
            u.Email == normalized && !u.IsDeleted && (ignoreUserId == null || u.Id != ignoreUserId));
    }
}
