
using Application.Dto.Categorys;
using Application.Dto.Products;
using Application.Features.Categorys.Queries;
using Application.Interfaces.UnitOfWorkRepositories;
using AutoMapper;
using Domain.Entities.Categorys;
using Domain.Entities.Products;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Shared;

namespace Application.Features.Products.Queries;

public class GetAllProductQuery : IRequest<PaginatedResult<GetProductDto>>
{
    public int? CategoryId { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
}
internal class GetAllProductQueryHandler : IRequestHandler<GetAllProductQuery, PaginatedResult<GetProductDto>>
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public GetAllProductQueryHandler(IMapper mapper, IUnitOfWork unitOfWork)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }
    public async Task<PaginatedResult<GetProductDto>> Handle(GetAllProductQuery request, CancellationToken cancellationToken)
    {
        var queryable = _unitOfWork.Repository<Product>().Entities.AsQueryable();

        if (request.CategoryId.HasValue)
        {
            queryable = queryable.Where(x => x.CategoryId == request.CategoryId);
        }

        int count = await queryable.CountAsync();

        if (request.PageNumber != 0 && request.PageSize != 0)
        {
            queryable = queryable
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize);
        }
        var query = await queryable.ToListAsync();

        var map = _mapper.Map<List<GetProductDto>>(query);

        return PaginatedResult<GetProductDto>.Create(map, count, request.PageNumber, request.PageSize);
    }
}
