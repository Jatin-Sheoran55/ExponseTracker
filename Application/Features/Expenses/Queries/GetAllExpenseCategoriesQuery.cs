

using Application.Dto.Expenses;
using Application.Interfaces.UnitOfWorkRepositories;
using AutoMapper;
using Domain.Entities.Expenses;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Shared;

namespace Application.Features.Expenses.Queries;

public class GetAllExpenseCategoryQueries : IRequest<Result<List<GetExpenseCategoryDto>>>
{

}
internal class GetAllExpenseCategoryQueriesHandler : IRequestHandler<GetAllExpenseCategoryQueries, Result<List<GetExpenseCategoryDto>>>
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public GetAllExpenseCategoryQueriesHandler(IMapper mapper, IUnitOfWork unitOfWork)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<GetExpenseCategoryDto>>> Handle(GetAllExpenseCategoryQueries request, CancellationToken cancellationToken)
    {
        var Service = await _unitOfWork.Repository<ExpenseCategory>().GetAll();

        var map = _mapper.Map<List<GetExpenseCategoryDto>>(Service);

        return Result<List<GetExpenseCategoryDto>>.Success(map, "Category list");
    }
}
