
using Domain.Common;
using Domain.Commons.Enums.Orders;

namespace Domain.Entities.Orders;

public class Order : BaseAuditableEntity
{

    public int TableNo { get; set; }

    public string? Note { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    public List<OrderItem> Items { get; set; } = new List<OrderItem>();
}
