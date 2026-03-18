

using Domain.Common;
using Domain.Commons.Enums.Users.UserRoleType;

namespace Domain.Entities.Users.UserProfiles;

public class UserProfile : BaseAuditableEntity
{
    public string UserId { get; set; }
    public User User { get; set; }
    public decimal Weight { get; set; }
    public decimal Height { get; set; }
    public UserLevelType UserLevelType { get; set; }
    public DateTime DateOfBirth { get; set; }
    public string message { get; set; }
}
