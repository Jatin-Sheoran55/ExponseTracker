

using Domain.Common;

namespace Domain.Entities;

public class Table : BaseAuditableEntity
{
    public int TableNumber { get; set; }
}
