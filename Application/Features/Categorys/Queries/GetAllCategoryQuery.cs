
using Application.Dto.Categorys;
using Application.Features.Categorys.Command;
using Application.Interfaces.UnitOfWorkRepositories;
using AutoMapper;
using Domain.Entities.Categorys;
using MediatR;
using Shared;

namespace Application.Features.Categorys.Queries;

public class GetAllCategoryQuery : IRequest<Result<List<GetCategoryDto>>>
{

}
internal class GetAllCategoryQueryHandler : IRequestHandler<GetAllCategoryQuery, Result<List<GetCategoryDto>>>
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public GetAllCategoryQueryHandler(IMapper mapper, IUnitOfWork unitOfWork)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<GetCategoryDto>>> Handle(GetAllCategoryQuery request, CancellationToken cancellationToken)
    {
        var Vendor = await _unitOfWork.Repository<Category>().GetAll();

        var map = _mapper.Map<List<GetCategoryDto>>(Vendor);

        return Result<List<GetCategoryDto>>.Success(map, "Category list");
    }
}