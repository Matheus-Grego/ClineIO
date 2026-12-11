using ClineIO.Core.Entities;

namespace ClineIO.Core.Repositories;

public interface IRoleRepository
{
    Task<Role?> GetByName(string name);
}
