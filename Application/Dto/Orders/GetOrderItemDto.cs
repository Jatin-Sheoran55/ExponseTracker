

using Application.Common.Mappings.Commons;
using Application.Dto.CommonDtos;
using Domain.Entities.Orders;

namespace Application.Dto.Orders;

public class GetOrderItemDto : BaseDto,IMapFrom<OrderItem>
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}
