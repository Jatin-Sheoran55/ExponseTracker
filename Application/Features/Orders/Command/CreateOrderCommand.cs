
using Application.Common.Mappings.Commons;
using Application.Dto.Orders;
using Application.Interfaces.UnitOfWorkRepositories;
using Domain.Entities.Orders;
using MediatR;
using Shared;

namespace Application.Features.Orders.Command;

public class CreateOrderCommand : IRequest<Result<string>>, ICreateMapFrom<Order>
{
    public int TableNo { get; set; }
    public string? Note { get; set; }

    public List<CreateOrderItemDto> Items { get; set; }
}

public class CreateOrderItemDto
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

internal class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, Result<string>>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateOrderCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<string>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var order = new Order
        {
            TableNo = request.TableNo,
            Note = request.Note
        };

        await _unitOfWork.Repository<Order>().AddAsync(order);
        await _unitOfWork.Save(cancellationToken);

        foreach (var item in request.Items)
        {
            var orderItem = new OrderItem
            {
                OrderId = order.Id,
                ProductId = item.ProductId,
                Quantity = item.Quantity
            };

            await _unitOfWork.Repository<OrderItem>().AddAsync(orderItem);
        }

        await _unitOfWork.Save(cancellationToken);

        return Result<string>.Success("Order Created Successfully");
    }
}
