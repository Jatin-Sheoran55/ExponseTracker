
using Application.Dto.Categorys;
using Application.Features.Categorys.Command;
using Application.Interfaces.UnitOfWorkRepositories;
using AutoMapper;
using Domain.Entities.Categorys;
using MediatR;
using Shared;

namespace Application.Features.Categorys.Queries;

public class GetCategoryByIdQuery : IRequest<Result<GetCategoryDto>>
{
    public int Id { get; set; }

    public GetCategoryByIdQuery(int id)
    {
        Id = id;
    }
}
internal class GetCategoryByIdQueryHandler : IRequestHandler<GetCategoryByIdQuery, Result<GetCategoryDto>>
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public GetCategoryByIdQueryHandler(IMapper mapper, IUnitOfWork unitOfWork)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<GetCategoryDto>> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
    {
        var Vendor = await _unitOfWork.Repository<Category>().GetByID(request.Id);

        if (Vendor == null)
        {
            return Result<GetCategoryDto>.BadRequest("Category not found.");
        }

        var mapData = _mapper.Map<GetCategoryDto>(Vendor);

        return Result<GetCategoryDto>.Success(mapData, "Category");
    }
}