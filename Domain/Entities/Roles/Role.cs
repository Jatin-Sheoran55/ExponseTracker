
using Domain.Entities.Organizations;
using Domain.Entities.Users.UserRoles;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace Domain.Entities.Roles;

public class Role : IdentityRole
{
    public List<UserRole> UserRoles { get; set; } = [];

    [ForeignKey("Organization")]
    public int? OrganizationId { get; set; }
    public Organization? Organization { get; set; }
}
