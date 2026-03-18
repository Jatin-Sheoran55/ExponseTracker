
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Common;
using Domain.Entities.Users;

namespace Domain.Entities.Profiles;

public class Profile : BaseAuditableEntity
{
    public string ImageUrl {  get; set; }
    public string FirstName { get; set; }
    public string Email { get; set; }
    [ForeignKey("User")]
    public string? UserId { get; set; }
    public User User { get; set; }

}
