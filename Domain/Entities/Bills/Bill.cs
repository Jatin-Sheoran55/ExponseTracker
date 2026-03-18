

using System.ComponentModel.DataAnnotations.Schema;
using Domain.Common;
using Domain.Commons.Enums.Bills;
using Domain.Entities.BillItems;
using Domain.Entities.Users;

namespace Domain.Entities.Bills;

public class Bill : BaseAuditableEntity
{
    public decimal TotalAmount { get; set; }
    public string? Note { get; set; }
    public BillStatus Status { get; set; } = BillStatus.Preparing;
    public bool IsPaid { get; set; } = false;
    public ICollection<BillItem> BillItems { get; set; } = new List<BillItem>();

    [ForeignKey("User")]
    public string? UserId { get; set; }
    public User User { get; set; }

    public int? TableId { get; set; }
    public Table Table { get; set; }
}
