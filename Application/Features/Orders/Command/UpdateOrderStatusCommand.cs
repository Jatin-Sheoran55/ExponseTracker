

using Application.Interfaces.UnitOfWorkRepositories;
using Domain.Commons.Enums.Orders;
using Domain.Entities.Orders;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Shared;

namespace Application.Features.Orders.Command;

public class UpdateOrderStatusCommand : IRequest<Result<string>>
{
    public int OrderId { get; set; }
    public OrderStatus Status { get; set; }
}
internal class UpdateOrderStatusCommandHandler : IRequestHandler<UpdateOrderStatusCommand, Result<string>>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateOrderStatusCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<string>> Handle( UpdateOrderStatusCommand request, CancellationToken cancellationToken)
    {
        
        var order = await _unitOfWork.Repository<Order>()
            .GetByID(request.OrderId);

        if (order == null)
            return Result<string>.BadRequest("Order not found");

        
        order.Status = request.Status;

     
        await _unitOfWork.Save(cancellationToken);

        return Result<string>.Success("Order status updated successfully");
    }
}
