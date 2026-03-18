
using System.ComponentModel.DataAnnotations.Schema;
using Domain.Common;
using Domain.Commons.Enums.Sales;

namespace Domain.Entities.Sales;

public class SalePayment : BaseAuditableEntity
{
    public PaymentMethod PaymentMethod { get; set; }

    public decimal Amount { get; set; }

    public PaymentStatus Status { get; set; }

    [ForeignKey("Sale")]
    public int? SaleId { get; set; }
    public Sale Sale {  get; set; }
}
