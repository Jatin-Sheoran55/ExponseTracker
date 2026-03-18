
using Application.Interfaces.UnitOfWorkRepositories;
using Domain.Commons.Enums.Orders;
using Domain.Entities.Orders;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Shared;

namespace Application.Features.Orders.Queries;

public class GetOrdersQuery : IRequest<Result<List<Order>>>
{
}
internal class GetOrdersQueryHandler  : IRequestHandler<GetOrdersQuery, Result<List<Order>>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetOrdersQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<List<Order>>> Handle( GetOrdersQuery request, CancellationToken cancellationToken)
    {
        var orders = await _unitOfWork.Repository<Order>()
            .Entities
            .Include(x => x.Items)
            .Where(x => x.Status != OrderStatus.Done)
            .ToListAsync();

        return Result<List<Order>>.Success(orders, "Orders fetched successfully");

    }
}
