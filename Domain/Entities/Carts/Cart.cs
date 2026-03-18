

using System.ComponentModel.DataAnnotations.Schema;
using Domain.Common;
using Domain.Entities.Products;

namespace Domain.Entities.Carts;

public class Cart : BaseAuditableEntity
{
    public int Quantity { get; set; }
  
    [ForeignKey("Product")]
    public int? ProductId { get; set; }
    public Product Product { get; set; }


    public int? TableId { get; set; }
    public Table Table { get; set; }
}
