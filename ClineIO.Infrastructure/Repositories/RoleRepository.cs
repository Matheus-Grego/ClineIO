using ClineIO.Core.Entities;
using ClineIO.Core.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ClineIO.Infrastructure.Repositories;

public class RoleRepository : IRoleRepository
{
    private readonly DbContextClineIO _context;

    public RoleRepository(DbContextClineIO context)
    {
        _context = context;
    }

    public async Task<Role?> GetByName(string name)
    {
        return await _context.Roles.AsNoTracking()
            .SingleOrDefaultAsync(r => r.Name == name && !r.IsDeleted);
    }
}
