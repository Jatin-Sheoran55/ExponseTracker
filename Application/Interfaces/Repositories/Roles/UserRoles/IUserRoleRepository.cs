

using Domain.Entities.Roles;

namespace Application.Interfaces.Repositories.Roles.UserRoles;

public interface IUserRoleRepository
{
    Task<bool> AddUserRole(string UserId, string RoleId);
    Task CreateUpdateUserRole(string userId, List<string> roles);
    Task<List<Role>> GetUserRole(string userId);
}
