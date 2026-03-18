
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Common;
using Domain.Entities.Users;

namespace Domain.Entities.Sales;

public class Sale : BaseAuditableEntity
{
    public decimal Amount { get; set; }
    public decimal Discount { get; set; }
    public decimal NetAmount { get; set; }

    public bool IsCompleted { get; set; }

    [ForeignKey("Table")]
    public int? TableId { get; set; }
    public Table Table { get; set; }

    public string UserId { get; set; }
    public User User { get; set; }

    public ICollection<SaleProduct> SaleProducts { get; set; }
    public ICollection<SalePayment> SalePayments { get; set; }
}
