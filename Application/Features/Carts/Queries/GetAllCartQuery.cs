

using Application.Dto.Carts;
using Application.Dto.Categorys;
using Application.Features.Categorys.Queries;
using Application.Interfaces.UnitOfWorkRepositories;
using AutoMapper;
using Domain.Entities.Carts;
using Domain.Entities.Categorys;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Shared;

namespace Application.Features.Carts.Queries;

public class GetAllCartQuery : IRequest<PaginatedResult<GetCartDto>>
{
    public int? ProductId { get; set; }
    public int PageNumber {  get; set; }
    public int PageSize { get; set; }
}
internal class GetAllCartQueryHandler : IRequestHandler<GetAllCartQuery, PaginatedResult<GetCartDto>>
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public GetAllCartQueryHandler(IMapper mapper, IUnitOfWork unitOfWork)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }
    public async Task<PaginatedResult<GetCartDto>> Handle(GetAllCartQuery request, CancellationToken cancellationToken)
    {
        var queryable = _unitOfWork.Repository<Cart>().Entities.AsQueryable();

        if (request.ProductId.HasValue)
        {
            queryable = queryable.Where(x => x.ProductId== request.ProductId);
        }

        int count = await queryable.CountAsync();

        if (request.PageNumber != 0 && request.PageSize != 0)
        {
            queryable = queryable
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize);
        }
        var query = await queryable.ToListAsync();

        var map = _mapper.Map<List<GetCartDto>>(query);

        return PaginatedResult<GetCartDto>.Create(map, count, request.PageNumber, request.PageSize);
    }
}
