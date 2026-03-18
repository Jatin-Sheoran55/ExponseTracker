

using Application.Dto.Carts;
using Application.Dto.Categorys;
using Application.Features.Categorys.Queries;
using Application.Interfaces.UnitOfWorkRepositories;
using AutoMapper;
using Domain.Entities.Carts;
using Domain.Entities.Categorys;
using MediatR;
using Shared;

namespace Application.Features.Carts.Queries;

public class GetCartByIdQuery : IRequest<Result<GetCartDto>>
{
    public int Id { get; set; }

    public GetCartByIdQuery(int id)
    {
        Id = id;
    }
}
internal class GetCartByIdQueryHandler : IRequestHandler<GetCartByIdQuery, Result<GetCartDto>>
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;

    public GetCartByIdQueryHandler(IMapper mapper, IUnitOfWork unitOfWork)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<GetCartDto>> Handle(GetCartByIdQuery request, CancellationToken cancellationToken)
    {
        var location = await _unitOfWork.Repository<Cart>().GetByID(request.Id);

        if (location == null)
        {
            return Result<GetCartDto>.BadRequest("Cart not found.");
        }

        var mapData = _mapper.Map<GetCartDto>(location);

        return Result<GetCartDto>.Success(mapData, "Cart");
    }
}