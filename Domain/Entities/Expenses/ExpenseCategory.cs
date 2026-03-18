

using Domain.Common;
using Domain.Commons.Enums.Expenses;

namespace Domain.Entities.Expenses;

public class ExpenseCategory : BaseAuditableEntity
{
    public string Name { get; set; }
    public string Icon { get; set; }
    public string Description { get; set; }
    public ExpenseType ExpenseType { get; set; }
}
