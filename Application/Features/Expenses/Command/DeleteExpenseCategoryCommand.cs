
using Application.Interfaces.UnitOfWorkRepositories;
using Domain.Entities.Expenses;
using MediatR;
using Shared;

namespace Application.Features.Expenses.Command;

public class DeleteExpenseCategoryCommand : IRequest<Result<string>>
{
    public int Id { get; set; }
}
internal class DeleteExpenseCategoryCommandHandler
    : IRequestHandler<DeleteExpenseCategoryCommand, Result<string>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteExpenseCategoryCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<string>> Handle( DeleteExpenseCategoryCommand request, CancellationToken cancellationToken)
    {
        var entity = await _unitOfWork.Repository<ExpenseCategory>()
            .GetByID(request.Id);

        if (entity == null)
            return Result<string>.NotFound("Expense category not found.");

        _unitOfWork.Repository<ExpenseCategory>().DeleteAsync(entity);
        await _unitOfWork.Save(cancellationToken);

        return Result<string>.Success("Expense category deleted successfully.");
    }
}