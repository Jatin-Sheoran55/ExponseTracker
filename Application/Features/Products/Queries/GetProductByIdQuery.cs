
using Application.Dto.Categorys;
using Application.Dto.Products;
using Application.Features.Categorys.Queries;
using Application.Interfaces.UnitOfWorkRepositories;
using AutoMapper;
using Domain.Entities.Categorys;
using Domain.Entities.Products;
using MediatR;
using Shared;

namespace Application.Features.Products.Queries;
public class GetProductByIdQuery : IRequest<Result<GetProductDto>>
{
    public int Id { get; set; }

    public GetProductByIdQuery(int id)
    {
        Id = id;
    }
}
internal class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, Result<GetProductDto>>
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public GetProductByIdQueryHandler(IMapper mapper, IUnitOfWork unitOfWork)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<GetProductDto>> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var location = await _unitOfWork.Repository<Product>().GetByID(request.Id);

        if (location == null)
        {
            return Result<GetProductDto>.BadRequest("Product not found.");
        }

        var mapData = _mapper.Map<GetProductDto>(location);

        return Result<GetProductDto>.Success(mapData, "Product");
    }
}