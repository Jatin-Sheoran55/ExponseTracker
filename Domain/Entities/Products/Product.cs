

using System.ComponentModel.DataAnnotations.Schema;
using Domain.Common;
using Domain.Entities.Categorys;

namespace Domain.Entities.Products;

public class Product : BaseAuditableEntity
{
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public string Profile {  get; set; }

    [ForeignKey("Category")]
    public int? CategoryId { get; set; }
    public Category Category { get; set; }
}
