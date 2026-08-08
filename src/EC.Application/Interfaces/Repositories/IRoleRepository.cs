using EC.Domain.Entities;

namespace EC.Application.Interfaces.Repositories;

public interface IRoleRepository
{
    Task<Role?> GetByIdAsync(int roleId);

    Task<Role?> GetByNameAsync(string roleName);

    Task<IReadOnlyList<Role>> GetAllAsync();
}
