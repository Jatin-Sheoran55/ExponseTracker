
using Application.Common.Mappings.Commons;
using Application.Interfaces.Services;
using Application.Interfaces.UnitOfWorkRepositories;
using AutoMapper;
using Domain.Commons.Enums.Expenses;
using Domain.Entities.Expenses;
using MediatR;
using Microsoft.AspNetCore.Http;
using Shared;

namespace Application.Features.Expenses.Command;

public class CreateExpenseCategoryCommand : IRequest<Result<string>>, ICreateMapFrom<ExpenseCategory>
{
    public string Name { get; set; }
    public string Description { get; set; }
    public string Icon { get; set; }
    public ExpenseType ExpenseType { get; set; }
}
internal class CreateExpenseCategoryCommandHandler : IRequestHandler<CreateExpenseCategoryCommand, Result<string>>
{
    private readonly IUnitOfWork _unitOfWork;

    private readonly IMapper _mapper;

    public CreateExpenseCategoryCommandHandler(IMapper mapper, IUnitOfWork unitOfWork)
    {
        _mapper = mapper;

        _unitOfWork = unitOfWork;
    }

    public async Task<Result<string>> Handle(CreateExpenseCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = _mapper.Map<ExpenseCategory>(request);
        await _unitOfWork.Repository<ExpenseCategory>().AddAsync(category);
        await _unitOfWork.Save(cancellationToken);
        return Result<string>.Success("Expense Category Successfully");
    }
}