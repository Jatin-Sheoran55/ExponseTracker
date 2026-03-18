

using Application.Common.Mappings.Commons;
using Domain.Commons.Enums.Users.UserRoleType;
using Domain.Entities.Users.UserProfiles;

namespace Application.Dto.Users.UserProfiles;

public class GetUserProfileDto : IMapFrom<UserProfile>
{
    public string UserId { get; set; }
    public string Name { get; set; }
    public int PhoneNumber { get; set; }
    public string Email { get; set; }
    public decimal Weight { get; set; }
    public decimal Height { get; set; }
    public UserLevelType UserLevelType { get; set; }
    public decimal age { get; set; }
    public string message { get; set; }
}
