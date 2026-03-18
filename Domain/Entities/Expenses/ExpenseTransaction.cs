

using System.ComponentModel.DataAnnotations.Schema;
using Domain.Common;
using Domain.Commons.Enums.Expenses;
using Domain.Entities.Users;

namespace Domain.Entities.Expenses;

public class ExpenseTransaction : BaseAuditableEntity
{
  

    public decimal Amount { get; set; }
    public DateTime ExpenseDate { get; set; }
    public ExpenseType ExpenseType { get; set; }
    public string Note { get; set; }

   
    [ForeignKey("ExpenseCategory")]
    public int? ExpenseCategoryId { get; set; }
    public ExpenseCategory ExpenseCategory { get; set; }

    [ForeignKey("User")]
    public string? UserId { get; set; }
    public User User { get; set; }
}
