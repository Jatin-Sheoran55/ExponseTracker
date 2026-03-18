
using Application.Dto.Categorys;
using Application.Dto.Expenses;
using Application.Features.Categorys.Queries;
using Application.Interfaces.UnitOfWorkRepositories;
using AutoMapper;
using Domain.Entities.Categorys;
using Domain.Entities.Expenses;
using MediatR;
using Shared;

namespace Application.Features.Expenses.Queries;

public class  GetExpenseCategoryByIdQuery : IRequest<Result<GetExpenseCategoryDto>>
{
    public int Id { get; set; }

    public GetExpenseCategoryByIdQuery(int id)
    {
        Id = id;
    }
}
internal class GetExpenseCategoryByIdQueryHandler : IRequestHandler<GetExpenseCategoryByIdQuery, Result<GetExpenseCategoryDto>>
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public GetExpenseCategoryByIdQueryHandler(IMapper mapper, IUnitOfWork unitOfWork)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<GetExpenseCategoryDto>> Handle(GetExpenseCategoryByIdQuery request, CancellationToken cancellationToken)
    {
        var location = await _unitOfWork.Repository<ExpenseCategory>().GetByID(request.Id);

        if (location == null)
        {
            return Result<GetExpenseCategoryDto>.BadRequest("ExpenseCategory not found.");
        }

        var mapData = _mapper.Map<GetExpenseCategoryDto>(location);

        return Result<GetExpenseCategoryDto>.Success("ExpenseCategory not found.");
    }
}