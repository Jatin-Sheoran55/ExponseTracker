
using Application.Interfaces.Services;
using Application.Interfaces.UnitOfWorkRepositories;
using AutoMapper;
using Domain.Commons.Enums.Expenses;
using Domain.Entities.Expenses;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Shared;

namespace Application.Features.Expenses.Command;

public class UpdateExpenseCategoryCommand : IRequest<Result<ExpenseCategory>>
{

    public int Id { get; set; }
    public CreateExpenseCategoryCommand CreateCommand { get; set; } = new();

    public UpdateExpenseCategoryCommand(int id, CreateExpenseCategoryCommand createCommand)
    {
        Id = id;
        CreateCommand = createCommand;
    }
}
internal class UpdateExpenseCategoryCommandHandler : IRequestHandler<UpdateExpenseCategoryCommand, Result<ExpenseCategory>>
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateExpenseCategoryCommandHandler(IMapper mapper, IUnitOfWork unitOfWork)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<ExpenseCategory>> Handle(UpdateExpenseCategoryCommand request, CancellationToken cancellationToken)
    {

        var Service = await _unitOfWork.Repository<ExpenseCategory>().Entities.FirstOrDefaultAsync(x => x.Id == request.Id);

        if (Service == null)
        {
            return Result<ExpenseCategory>.BadRequest("Sorry id not found");
        }

        _mapper.Map(request.CreateCommand, Service);

        await _unitOfWork.Repository<ExpenseCategory>().UpdateAsync(Service);
        await _unitOfWork.Save(cancellationToken);

        return Result<ExpenseCategory>.Success("Update Category...");
    }
}
    