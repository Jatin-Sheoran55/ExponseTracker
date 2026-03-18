
//using System.ComponentModel.DataAnnotations;
//using Application.Common.Mappings.Commons;
//using Application.Interfaces.UnitOfWorkRepositories;
//using Domain.Commons.Enums.Expenses;
//using Domain.Entities.Expenses;
//using Domain.Entities.Users;
//using MediatR;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.EntityFrameworkCore;
//using Shared;

//namespace Application.Features.Expenses.Command;

//public class CreateExpenseTransactionCommand : IRequest<Result<string>>, ICreateMapFrom<ExpenseTransaction>
//{
//    public decimal Amount { get; set; }
//    public DateTime ExpenseDate { get; set; }
//    public string Note { get; set; }
//    [Required]
//    public int ExpenseCategoryId { get; set; }
//    [Required]
//    public string UserId { get; set; }
//}

//internal class CreateExpenseTransactionCommandHandler  : IRequestHandler<CreateExpenseTransactionCommand, Result<string>>
//{
//    private readonly IUnitOfWork _unitOfWork;
//    private readonly UserManager<User> _userManager;

//    public CreateExpenseTransactionCommandHandler(IUnitOfWork unitOfWork, UserManager<User> userManager)
//    {
//        _unitOfWork = unitOfWork;
//        _userManager = userManager;
//    }

//    public async Task<Result<string>> Handle( CreateExpenseTransactionCommand request,   CancellationToken cancellationToken)
//    {
//        var category = await _unitOfWork.Repository<ExpenseCategory>()
//            .GetByID(request.ExpenseCategoryId);

//        if (category == null)
//            return Result<string>.BadRequest("Category not found");

//       var user = await _userManager.FindByIdAsync(request.UserId);

//        if (user == null)
//            return Result<string>.BadRequest("User not found");

//        user.Balance ??= 0;

//        if (category.ExpenseType == ExpenseType.Expense)
//            user.Balance -= request.Amount;
//        else
//            user.Balance += request.Amount;

//        await _userManager.UpdateAsync(user);

//        var entity = new ExpenseTransaction
//        {
//            UserId = request.UserId,
//            ExpenseCategoryId = request.ExpenseCategoryId,
//            Amount = request.Amount,
//            ExpenseDate = request.ExpenseDate,
//            Note = request.Note
//        };

//        await _unitOfWork.Repository<ExpenseTransaction>().AddAsync(entity);
//        await _unitOfWork.Save(cancellationToken);

//        return Result<string>.Success("Transaction created successfully");
//    }
//}