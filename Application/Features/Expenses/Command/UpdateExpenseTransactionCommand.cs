
//using Application.Interfaces.UnitOfWorkRepositories;
//using Domain.Commons.Enums.Expenses;
//using Domain.Entities.Expenses;
//using MediatR;
//using Shared;

//namespace Application.Features.Expenses.Command;

//public class UpdateExpenseTransactionCommand : IRequest<Result<string>>
//{
//    public int Id { get; set; }
//    public CreateExpenseTransactionCommand CreateCommand { get; set; } = new();

//    public UpdateExpenseTransactionCommand(int id, CreateExpenseTransactionCommand command)
//    {
//        Id = id;
//        CreateCommand = command;
//    }
//}
//internal class UpdateExpenseTransactionCommandHandler  : IRequestHandler<UpdateExpenseTransactionCommand, Result<string>>
//{
//    private readonly IUnitOfWork _unitOfWork;

//    public UpdateExpenseTransactionCommandHandler(IUnitOfWork unitOfWork)
//    {
//        _unitOfWork = unitOfWork;
//    }

//    public async Task<Result<string>> Handle(   UpdateExpenseTransactionCommand request,   CancellationToken cancellationToken)
//    {
//        var entity = await _unitOfWork.Repository<ExpenseTransaction>()
//            .GetByID(request.Id);

//        if (entity == null)
//            return Result<string>.BadRequest("Transaction not found");

//        entity.Amount = request.CreateCommand.Amount;
//        entity.Note = request.CreateCommand.Note;
//        entity.ExpenseDate = request.CreateCommand.ExpenseDate;
//        entity.ExpenseCategoryId = request.CreateCommand.ExpenseCategoryId;

//        await _unitOfWork.Repository<ExpenseTransaction>().UpdateAsync(entity);
//        await _unitOfWork.Save(cancellationToken);

//        return Result<string>.Success("Updated successfully");
//    }
//}