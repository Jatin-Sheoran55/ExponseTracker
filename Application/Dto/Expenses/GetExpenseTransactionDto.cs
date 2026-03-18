

using Application.Common.Mappings.Commons;
using Application.Dto.CommonDtos;
using Domain.Commons.Enums.Expenses;
using Domain.Entities.Expenses;

namespace Application.Dto.Expenses;

public class GetExpenseTransactionDto : BaseDto,IMapFrom<ExpenseTransaction>
{
    public string? UserId { get; set; }
    public int? ExpenseCategoryId { get; set; }
  
    public decimal Amount { get; set; }
    public string Note { get; set; }
    public DateTime ExpenseDate { get; set; }
}
