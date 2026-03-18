

//using Application.Interfaces.UnitOfWorkRepositories;
//using Domain.Entities.Expenses;
//using MediatR;
//using Microsoft.EntityFrameworkCore;
//using Shared;

//namespace Application.Features.Expenses.Command;

//public class DeleteExpenseTransactionCommand : IRequest<Result<bool>>
//{
//    public int Id { get; set; }

//    public DeleteExpenseTransactionCommand(int id)
//    {
//        Id = id;
//    }
//}
//internal class DeleteExpenseTransactionCommandHandler  : IRequestHandler<DeleteExpenseTransactionCommand, Result<bool>>
//{
//    private readonly IUnitOfWork _unitOfWork;

//    public DeleteExpenseTransactionCommandHandler(IUnitOfWork unitOfWork)
//    {
//        _unitOfWork = unitOfWork;
//    }

//    public async Task<Result<bool>> Handle(  DeleteExpenseTransactionCommand request,  CancellationToken cancellationToken)
//    {
//        var exists = await _unitOfWork.Repository<ExpenseTransaction>()
//            .Entities.AnyAsync(x => x.Id == request.Id);

//        if (!exists)
//            return Result<bool>.BadRequest("Transaction not found");

//        await _unitOfWork.Repository<ExpenseTransaction>()
//            .DeleteAsync(request.Id);

//        await _unitOfWork.Save(cancellationToken);

//        return Result<bool>.Success(true, "Transaction deleted successfully");
//    }
//}