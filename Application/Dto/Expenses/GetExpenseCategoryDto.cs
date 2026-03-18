

using Application.Common.Mappings.Commons;
using Application.Dto.CommonDtos;
using Domain.Commons.Enums.Expenses;
using Domain.Entities.Expenses;

namespace Application.Dto.Expenses;

public class GetExpenseCategoryDto : BaseDto, IMapFrom<ExpenseCategory>
{
    public string Name { get; set; }
    public string Description { get; set; }
    public string Icon { get; set; }
    public ExpenseType ExpenseType { get; set; }
}
