

namespace Application.Interfaces.Repositories.Roles;

public interface IRoleRepository
{
    Task<string> GetRoleByName(string roleName, int organizationId);
}
