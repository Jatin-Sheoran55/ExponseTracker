

using System.ComponentModel.DataAnnotations.Schema;
using Domain.Common;
using Domain.Entities.Products;

namespace Domain.Entities.Sales;

public class SaleProduct : BaseAuditableEntity
{
    public int Quantity { get; set; }

    [ForeignKey("Product")]
    public int? ProductId { get; set; }
    public Product Product { get; set; }

    public int? SaleId { get; set; }
    public Sale Sale { get; set; }

}
