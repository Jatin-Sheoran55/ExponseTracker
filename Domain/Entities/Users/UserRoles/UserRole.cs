
using System.Data;
using Domain.Entities.Roles;
using Microsoft.AspNetCore.Identity;

namespace Domain.Entities.Users.UserRoles;

public class UserRole : IdentityUserRole<string>
{
    public User User { get; set; }
    public Role Role { get; set; }
}
