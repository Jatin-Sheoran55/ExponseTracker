

using Domain.Common;

namespace Domain.Entities.Categorys;

public class Category : BaseAuditableEntity
{
    public string Name { get; set; }
    public string Profile {  get; set; }    
    public string Description { get; set; }
}
